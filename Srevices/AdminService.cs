using HabitTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services;

/// <summary>
/// DTO-модель для удобного отображения информации о пользователе в таблице администратора.
/// </summary>
public record UserAdminDto(
    int Id,
    string Login,
    string RoleName,
    bool IsBlocked,
    DateTime CreatedAt,
    int HabitsCount
);

/// <summary>
/// Сервис управления пользователями и получения общей аналитики по системе для роли Admin.
/// </summary>
public class AdminService
{
    /// <summary>
    /// Асинхронно загружает список всех зарегистрированных пользователей с их ролями и количеством привычек.
    /// </summary>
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

    /// <summary>
    /// Переключает статус блокировки пользователя (IsBlocked) в базе данных.
    /// </summary>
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

    /// <summary>
    /// Назначает выбранному пользователю роль 'Admin'.
    /// </summary>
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

    /// <summary>
    /// Собирает общую статистику по базе данных: количество пользователей и самую популярную вредную привычку.
    /// </summary>
    public async Task<(int TotalUsers, int TotalHabits, string MostCommonHabit)> GetGlobalStatisticsAsync()
    {
        await using var context = new AppDbContext();

        int totalUsers = await context.Users.CountAsync();
        int totalHabits = await context.Habits.CountAsync();

        // Группируем привычки по названию (без учета регистра и лишних пробелов) и находим самую частую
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
}
