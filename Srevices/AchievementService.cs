using HabitTracker.Data;
using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services;

public class AchievementService
{
    private static readonly List<(string Code, string Title, string Description)> AvailableAchievements =
    [
        ("FIRST_DAY", "Первый шаг (1 день)", "Вы продержались без вредной привычки 24 часа!"),
        ("WEEK_CLEAN", "Железная воля (7 дней)", "Целая неделя чистой жизни без срывов!"),
        ("MONTH_CLEAN", "Новая жизнь (30 дней)", "30 дней без привычки — она официально в прошлом!"),
        ("SAVE_1000", "Первая тысяча (1000 руб.)", "Вы сэкономили более 1000 рублей на отказе от привычек!")
    ];

    private static readonly string[] MotivationalQuotes =
    [
        "Каждый день без вредной привычки делает вас сильнее и свободнее!",
        "Маленькие ежедневные победы приводят к большим жизненным результатам.",
        "Вы уже прошли часть пути — не сдавайтесь ради сиюминутной слабости.",
        "Сэкономленные деньги и время — лучшая инвестиция в ваше будущее.",
        "Дисциплина — это выбор между тем, чего хочется сейчас, и тем, чего хочется больше всего."
    ];

    public string GetRandomQuote()
    {
        return MotivationalQuotes[Random.Shared.Next(MotivationalQuotes.Length)];
    }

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

    public async Task<List<UserAchievement>> CheckAndUnlockAchievementsAsync(List<Habit> habits)
    {
        var currentUser = SessionManager.CurrentUser;
        if (currentUser is null || habits.Count == 0)
            return [];

        int maxDaysClean = habits.Max(h => h.DaysClean);
        decimal totalMoneySaved = habits.Sum(h => h.MoneySaved);

        var earnedCodes = new List<string>();
        if (maxDaysClean >= 1) earnedCodes.Add("FIRST_DAY");
        if (maxDaysClean >= 7) earnedCodes.Add("WEEK_CLEAN");
        if (maxDaysClean >= 30) earnedCodes.Add("MONTH_CLEAN");
        if (totalMoneySaved >= 1000m) earnedCodes.Add("SAVE_1000");

        if (earnedCodes.Count == 0)
            return [];

        var newlyUnlocked = new List<UserAchievement>();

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

        try
        {
            await using var context = new AppDbContext();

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
        }

        return newlyUnlocked;
    }
}
