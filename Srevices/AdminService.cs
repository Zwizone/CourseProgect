using HabitTracker.Data;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HabitTracker.Services;

public record UserAdminDto(
    int Id,
    string Login,
    string RoleName,
    bool IsBlocked,
    DateTime CreatedAt,
    int HabitsCount
);

public class AdminService
{
    public async Task<List<UserAdminDto>> GetAllUsersAsync()
    {
        await using var context = new AppDbContext();

        return await context.Users
            .Include(u => u.Role)
            .Include(u => u.Habits)
            .OrderBy(u => u.Id)
            .Select(u => new UserAdminDto(
                u.Id,
                u.Login,
                u.Role != null ? u.Role.Name : "Неизвестно",
                u.IsBlocked,
                u.CreatedAt,
                u.Habits.Count
            ))
            .ToListAsync();
    }

    public async Task<(bool Success, string Message)> ToggleUserBlockAsync(int targetUserId)
    {
        if (!SessionManager.IsAdmin)
            return (false, "Недостаточно прав для выполнения операции.");

        if (SessionManager.CurrentUser?.Id == targetUserId)
            return (false, "Вы не можете заблокировать собственную учетную запись.");

        try
        {
            await using var context = new AppDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (user is null)
                return (false, "Пользователь не найден в базе данных.");

            user.IsBlocked = !user.IsBlocked;
            await context.SaveChangesAsync();

            string statusText = user.IsBlocked ? "заблокирован" : "разблокирован";
            return (true, $"Пользователь '{user.Login}' успешно {statusText}.");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при изменении статуса блокировки: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> PromoteToAdminAsync(int targetUserId)
    {
        if (!SessionManager.IsAdmin)
            return (false, "Недостаточно прав для выполнения операции.");

        try
        {
            await using var context = new AppDbContext();

            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == targetUserId);

            if (user is null)
                return (false, "Пользователь не найден.");

            if (user.Role?.Name == "Admin")
                return (false, $"Пользователь '{user.Login}' уже является администратором.");

            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole is null)
                return (false, "Ошибка конфигурации БД: роль 'Admin' не найдена.");

            user.RoleId = adminRole.Id;
            await context.SaveChangesAsync();

            return (true, $"Пользователю '{user.Login}' назначена роль администратора.");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при назначении роли: {ex.Message}");
        }
    }

    public async Task<(int TotalUsers, int TotalHabits, string MostCommonHabit)> GetGlobalStatisticsAsync()
    {
        await using var context = new AppDbContext();

        int totalUsers = await context.Users.CountAsync();
        int totalHabits = await context.Habits.CountAsync();

        var habitNames = await context.Habits
            .Select(h => h.Name)
            .ToListAsync();

        string mostCommonHabit = habitNames.Count == 0
            ? "Пока нет данных"
            : habitNames
                .GroupBy(name => name.Trim(), StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .Select(g => $"{g.Key} ({g.Count()} чел.)")
                .First();

        return (totalUsers, totalHabits, mostCommonHabit);
    }
    /// <summary>
    /// Формирует полноценный PDF-отчет по системе и сохраняет его по указанному пути (доступно только Admin).
    /// </summary>
    public async Task ExportPdfReportAsync(string filePath)
    {
        if (!SessionManager.IsAdmin)
            throw new UnauthorizedAccessException("Экспорт отчетов доступен только администратору.");

        // Устанавливаем бесплатную лицензию Community для QuestPDF
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseSystemFonts = true;

        await using var context = new AppDbContext();

        var users = await context.Users
            .Include(u => u.Role)
            .Include(u => u.Habits)
                .ThenInclude(h => h.Relapses)
            .OrderBy(u => u.Id)
            .ToListAsync();

        var (totalUsers, totalHabits, mostCommonHabit) = await GetGlobalStatisticsAsync();

        // Генерация PDF-документа
        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.PageColor(Colors.White);
                // Используем системный шрифт Segoe UI или Arial для корректной кириллицы
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                // 1. Шапка отчета
                page.Header().Column(col =>
                {
                    col.Item().Text("СВОДНЫЙ ОТЧЕТ СИСТЕМЫ ТРЕКИНГА ПРИВЫЧЕК")
                        .FontSize(16).SemiBold().FontColor(Colors.Blue.Darken2);

                    col.Item().PaddingTop(4).Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(9).FontColor(Colors.Grey.Darken1);

                    col.Item().PaddingVertical(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });

                // 2. Основное содержимое (сводка + таблица)
                page.Content().Column(col =>
                {
                    // Блок общей статистики
                    col.Item().Background(Colors.Grey.Lighten4).Padding(10).Column(statsCol =>
                    {
                        statsCol.Item().Text("Общая аналитика по базе данных:").SemiBold().FontSize(11);
                        statsCol.Item().PaddingTop(4).Text($"• Всего зарегистрированных пользователей: {totalUsers}");
                        statsCol.Item().Text($"• Всего отслеживаемых привычек: {totalHabits}");
                        statsCol.Item().Text($"• Самая популярная вредная привычка: {mostCommonHabit}");
                    });

                    col.Item().PaddingTop(15).PaddingBottom(5).Text("Детализация по пользователям:").SemiBold().FontSize(12);

                    // Таблица пользователей
                    col.Item().Table(table =>
                    {
                        // Настройка ширины колонок
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);  // ID
                            columns.RelativeColumn(2);   // Логин
                            columns.RelativeColumn(1.5f);// Роль
                            columns.RelativeColumn(1.8f);// Статус
                            columns.ConstantColumn(65);  // Привычек
                            columns.ConstantColumn(60);  // Срывов
                            columns.RelativeColumn(2);   // Сэкономлено
                        });

                        // Заголовки таблицы
                        table.Header(header =>
                        {
                            static IContainer HeaderStyle(IContainer container) =>
                                container.Background(Colors.Blue.Darken2).Padding(5);

                            header.Cell().Element(HeaderStyle).Text("ID").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(HeaderStyle).Text("Логин").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(HeaderStyle).Text("Роль").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(HeaderStyle).Text("Статус").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(HeaderStyle).Text("Привычек").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(HeaderStyle).Text("Срывов").FontColor(Colors.White).SemiBold();
                            header.Cell().Element(HeaderStyle).Text("Экономия (₽)").FontColor(Colors.White).SemiBold();
                        });

                        // Строки с данными
                        foreach (var u in users)
                        {
                            string role = u.Role?.Name ?? "—";
                            string status = u.IsBlocked ? "Заблокирован" : "Активен";
                            int relapsesCount = u.Habits.Sum(h => h.Relapses.Count);
                            decimal moneySaved = u.Habits.Sum(h => h.MoneySaved);

                            static IContainer CellStyle(IContainer container) =>
                                container.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5);

                            table.Cell().Element(CellStyle).Text(u.Id.ToString());
                            table.Cell().Element(CellStyle).Text(u.Login);
                            table.Cell().Element(CellStyle).Text(role);
                            table.Cell().Element(CellStyle).Text(status)
                                .FontColor(u.IsBlocked ? Colors.Red.Medium : Colors.Green.Darken2);
                            table.Cell().Element(CellStyle).Text(u.Habits.Count.ToString());
                            table.Cell().Element(CellStyle).Text(relapsesCount.ToString());
                            table.Cell().Element(CellStyle).Text($"{moneySaved:N2}");
                        }
                    });
                });

                // 3. Нижний колонтитул с нумерацией страниц
                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Страница ");
                    x.CurrentPageNumber();
                    x.Span(" из ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf(filePath);
    }

}
