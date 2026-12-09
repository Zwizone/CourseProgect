using HabitTracker.Data;
using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services;

/// <summary>
/// Сервис геймификации: проверяет прогресс пользователя, выдает новые достижения
/// и возвращает мотивационные сообщения.
/// </summary>
public class AchievementService
{
    // Справочник всех доступных в системе достижений
    private static readonly List<(string Code, string Title, string Description)> AvailableAchievements =
    [
        ("FIRST_DAY", "Первый шаг (1 день)", "Вы продержались без вредной привычки 24 часа!"),
        ("WEEK_CLEAN", "Железная воля (7 дней)", "Целая неделя чистой жизни без срывов!"),
        ("MONTH_CLEAN", "Новая жизнь (30 дней)", "30 дней без привычки — она официально в прошлом!"),
        ("SAVE_1000", "Первая тысяча (1000 руб.)", "Вы сэкономили более 1000 рублей на отказе от привычек!")
    ];

    // Набор мотивационных цитат для ежечасных уведомлений в трее
    private static readonly string[] MotivationalQuotes =
    [
        "Каждый день без вредной привычки делает вас сильнее и свободнее!",
        "Маленькие ежедневные победы приводят к большим жизненным результатам.",
        "Вы уже прошли часть пути — не сдавайтесь ради сиюминутной слабости.",
        "Сэкономленные деньги и время — лучшая инвестиция в ваше будущее.",
        "Дисциплина — это выбор между тем, чего хочется сейчас, и тем, чего хочется больше всего."
    ];

    /// <summary>
    /// Возвращает случайную мотивационную цитату.
    /// </summary>
    public string GetRandomQuote()
    {
        return MotivationalQuotes[Random.Shared.Next(MotivationalQuotes.Length)];
    }

    /// <summary>
    /// Получает список всех разблокированных достижений текущего пользователя.
    /// </summary>
    public async Task<List<UserAchievement>> GetUserAchievementsAsync()
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null)
            return [];

        if (SessionManager.IsGuest)
        {
            return currentUser.Achievements
                .OrderByDescending(a => a.UnlockedAt)
                .ToList();
        }

        await using var context = new AppDbContext();
        return await context.UserAchievements
            .Where(a => a.UserId == currentUser.Id)
            .OrderByDescending(a => a.UnlockedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Проверяет привычки пользователя, выдает новые достижения и возвращает список только что полученных наград.
    /// </summary>
    public async Task<List<UserAchievement>> CheckAndUnlockAchievementsAsync(List<Habit> habits)
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null || habits.Count == 0)
            return [];

        // Вычисляем текущие показатели пользователя
        int maxDaysClean = habits.Max(h => h.DaysClean);
        decimal totalMoneySaved = habits.Sum(h => h.MoneySaved);

        // Определяем, какие коды достижений выполнены на данный момент
        var earnedCodes = new List<string>();
        if (maxDaysClean >= 1) earnedCodes.Add("FIRST_DAY");
        if (maxDaysClean >= 7) earnedCodes.Add("WEEK_CLEAN");
        if (maxDaysClean >= 30) earnedCodes.Add("MONTH_CLEAN");
        if (totalMoneySaved >= 1000m) earnedCodes.Add("SAVE_1000");

        if (earnedCodes.Count == 0)
            return [];

        var newlyUnlocked = new List<UserAchievement>();

        // 1. Ветка для гостевого режима (работа в памяти)
        if (SessionManager.IsGuest)
        {
            foreach (string code in earnedCodes)
            {
                bool alreadyHas = currentUser.Achievements.Any(a => a.AchievementCode == code);
                if (!alreadyHas)
                {
                    var template = AvailableAchievements.First(a => a.Code == code);
                    var achievement = new UserAchievement
                    {
                        Id = currentUser.Achievements.Count + 1,
                        UserId = 0,
                        AchievementCode = template.Code,
                        Title = template.Title,
                        Description = template.Description,
                        UnlockedAt = DateTime.Now
                    };

                    currentUser.Achievements.Add(achievement);
                    newlyUnlocked.Add(achievement);
                }
            }

            return newlyUnlocked;
        }

        // 2. Ветка для зарегистрированных пользователей (сохранение в MySQL)
        try
        {
            await using var context = new AppDbContext();

            // Получаем коды уже открытых достижений пользователя из БД
            var existingCodes = await context.UserAchievements
                .Where(a => a.UserId == currentUser.Id)
                .Select(a => a.AchievementCode)
                .ToListAsync();

            foreach (string code in earnedCodes)
            {
                if (!existingCodes.Contains(code))
                {
                    var template = AvailableAchievements.First(a => a.Code == code);
                    var achievement = new UserAchievement
                    {
                        UserId = currentUser.Id,
                        AchievementCode = template.Code,
                        Title = template.Title,
                        Description = template.Description,
                        UnlockedAt = DateTime.Now
                    };

                    context.UserAchievements.Add(achievement);
                    newlyUnlocked.Add(achievement);
                }
            }

            if (newlyUnlocked.Count > 0)
            {
                await context.SaveChangesAsync();
            }
        }
        catch
        {
            // Игнорируем фоновые ошибки БД при проверке достижений, чтобы не прерывать работу UI
        }

        return newlyUnlocked;
    }
}
