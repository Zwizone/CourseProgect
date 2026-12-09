using HabitTracker.Data;
using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services;

/// <summary>
/// Сервис для управления привычками, фиксации срывов и расчета сэкономленных ресурсов.
/// Автоматически переключается между MySQL (для User/Admin) и оперативной памятью (для Guest).
/// </summary>
public class HabitService
{
    /// <summary>
    /// Получает список всех привычек текущего пользователя вместе с историей срывов.
    /// </summary>
    public async Task<List<Habit>> GetUserHabitsAsync()
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null)
            return [];

        // Для гостя возвращаем локальный список из оперативной памяти
        if (SessionManager.IsGuest)
        {
            return currentUser.Habits.ToList();
        }

        await using var context = new AppDbContext();
        return await context.Habits
            .Include(h => h.Relapses)
            .Where(h => h.UserId == currentUser.Id)
            .OrderByDescending(h => h.StartDate)
            .ToListAsync();
    }

    /// <summary>
    /// Добавляет новую привычку с базовой валидацией входных данных.
    /// </summary>
    public async Task<(bool Success, string Message)> AddHabitAsync(
        string name,
        decimal costPerDay,
        int minutesPerDay,
        DateTime? startDate = null)
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null)
            return (false, "Пользователь не авторизован.");

        // 1. Валидация ввода
        name = name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name) || name.Length < 2)
            return (false, "Название привычки должно содержать минимум 2 символа.");

        if (costPerDay < 0)
            return (false, "Стоимость в день не может быть отрицательной.");

        if (minutesPerDay < 0 || minutesPerDay > 1440)
            return (false, "Затраты времени должны быть в диапазоне от 0 до 1440 минут (24 часа).");

        var effectiveStartDate = startDate ?? DateTime.Now;
        if (effectiveStartDate > DateTime.Now)
            return (false, "Дата начала воздержания не может быть в будущем.");

        var newHabit = new Habit
        {
            UserId = currentUser.Id,
            Name = name,
            StartDate = effectiveStartDate,
            CostPerDay = costPerDay,
            MinutesPerDay = minutesPerDay
        };

        // 2. Ветка для гостевого режима (сохранение только в памяти)
        if (SessionManager.IsGuest)
        {
            int nextId = currentUser.Habits.Count > 0
                ? currentUser.Habits.Max(h => h.Id) + 1
                : 1;

            newHabit.Id = nextId;
            currentUser.Habits.Add(newHabit);

            return (true, "Привычка добавлена в демо-режим (в оперативную память).");
        }

        // 3. Ветка для зарегистрированных пользователей (сохранение в MySQL)
        try
        {
            await using var context = new AppDbContext();
            context.Habits.Add(newHabit);
            await context.SaveChangesAsync();

            return (true, "Привычка успешно добавлена!");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при сохранении в БД: {ex.Message}");
        }
    }

    /// <summary>
    /// Фиксирует срыв: записывает причину и количество продержавшихся дней в историю Relapses,
    /// после чего сбрасывает StartDate привычки на текущее время.
    /// </summary>
    public async Task<(bool Success, string Message)> RecordRelapseAsync(int habitId, string? reason)
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null)
            return (false, "Пользователь не авторизован.");

        string cleanReason = string.IsNullOrWhiteSpace(reason)
            ? "Причина не указана"
            : reason.Trim();

        // 1. Ветка для гостевого режима (работа в памяти)
        if (SessionManager.IsGuest)
        {
            var guestHabit = currentUser.Habits.FirstOrDefault(h => h.Id == habitId);
            if (guestHabit is null)
                return (false, "Привычка не найдена в демо-сессии.");

            int daysLasted = guestHabit.DaysClean;

            guestHabit.Relapses.Add(new Relapse
            {
                Id = guestHabit.Relapses.Count + 1,
                HabitId = guestHabit.Id,
                RelapseDate = DateTime.Now,
                Reason = cleanReason,
                DaysLasted = daysLasted
            });

            // Сбрасываем счетчик на текущее время
            guestHabit.StartDate = DateTime.Now;

            return (true, $"Срыв зафиксирован (вы продержались {daysLasted} дн.). Счетчик сброшен.");
        }

        // 2. Ветка для MySQL
        try
        {
            await using var context = new AppDbContext();

            var habit = await context.Habits
                .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == currentUser.Id);

            if (habit is null)
                return (false, "Привычка не найдена в базе данных.");

            int daysLasted = habit.DaysClean;

            var relapse = new Relapse
            {
                HabitId = habit.Id,
                RelapseDate = DateTime.Now,
                Reason = cleanReason,
                DaysLasted = daysLasted
            };

            context.Relapses.Add(relapse);

            // Сбрасываем дату начала воздержания
            habit.StartDate = DateTime.Now;

            await context.SaveChangesAsync();

            return (true, $"Срыв записан в историю (серия составила {daysLasted} дн.). Счетчик обнулен.");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при записи срыва: {ex.Message}");
        }
    }

    /// Удаляет привычку (вместе с историей срывов за счет каскадного удаления).
    public async Task<(bool Success, string Message)> DeleteHabitAsync(int habitId)
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null)
            return (false, "Пользователь не авторизован.");

        if (SessionManager.IsGuest)
        {
            var guestHabit = currentUser.Habits.FirstOrDefault(h => h.Id == habitId);
            if (guestHabit is null)
                return (false, "Привычка не найдена.");

            currentUser.Habits.Remove(guestHabit);
            return (true, "Привычка удалена из демо-сессии.");
        }

        try
        {
            await using var context = new AppDbContext();
            var habit = await context.Habits
                .FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == currentUser.Id);

            if (habit is null)
                return (false, "Привычка не найдена.");

            context.Habits.Remove(habit);
            await context.SaveChangesAsync();

            return (true, "Привычка успешно удалена.");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при удалении привычки: {ex.Message}");
        }
    }

    /// Асинхронно рассчитывает суммарно сэкономленные деньги (в рублях) и время (в часах)
    /// по всем активным привычкам текущего пользователя.
    public async Task<(decimal TotalMoneySaved, double TotalHoursSaved)> CalculateTotalSavingsAsync()
    {
        var habits = await GetUserHabitsAsync();

        if (habits.Count == 0)
            return (0m, 0.0);

        decimal totalMoney = habits.Sum(h => h.MoneySaved);
        int totalMinutes = habits.Sum(h => h.MinutesSaved);
        double totalHours = Math.Round(totalMinutes / 60.0, 1);

        return (totalMoney, totalHours);
    }
}
