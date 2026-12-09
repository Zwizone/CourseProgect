using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;
using System.Reflection.Emit;

namespace HabitTracker.Data;

/// <summary>
/// Контекст базы данных Entity Framework Core для работы с MySQL.
/// </summary>
public class AppDbContext : DbContext
{
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<Relapse> Relapses => Set<Relapse>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Настраиваем подключение к MySQL только если конфигурация не была передана извне (например, через DI)
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySQL("server=localhost;database=HabitTrackerCoursework;user=root;password=root;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // --- Настройка сущности Role ---
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(r => r.Name).IsUnique();
        });

        // --- Настройка сущности User и связи User -> Role ---
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Login).IsUnique();

            entity.HasOne(u => u.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(u => u.RoleId)
                  .OnDelete(DeleteBehavior.Restrict); // Запрет удаления роли, если есть пользователи
        });

        // --- Настройка сущности Habit и связи Habit -> User ---
        modelBuilder.Entity<Habit>(entity =>
        {
            entity.Property(h => h.CostPerDay).HasPrecision(10, 2);

            entity.HasOne(h => h.User)
                  .WithMany(u => u.Habits)
                  .HasForeignKey(h => h.UserId)
                  .OnDelete(DeleteBehavior.Cascade); // Каскадное удаление привычек при удалении пользователя
        });

        // --- Настройка сущности Relapse и связи Relapse -> Habit ---
        modelBuilder.Entity<Relapse>(entity =>
        {
            entity.HasOne(r => r.Habit)
                  .WithMany(h => h.Relapses)
                  .HasForeignKey(r => r.HabitId)
                  .OnDelete(DeleteBehavior.Cascade); // Каскадное удаление истории срывов при удалении привычки
        });

        // --- Настройка сущности UserAchievement и связи UserAchievement -> User ---
        modelBuilder.Entity<UserAchievement>(entity =>
        {
            // Уникальный составной индекс: один пользователь не может получить одно достижение дважды
            entity.HasIndex(ua => new { ua.UserId, ua.AchievementCode }).IsUnique();

            entity.HasOne(ua => ua.User)
                  .WithMany(u => u.Achievements)
                  .HasForeignKey(ua => ua.UserId)
                  .OnDelete(DeleteBehavior.Cascade); // Каскадное удаление достижений при удалении пользователя
        });
    }
}
