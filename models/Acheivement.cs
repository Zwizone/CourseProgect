using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

/// <summary>
/// Достижение (награда), полученное пользователем.
/// </summary>
[Table("UserAchievements")]
public class UserAchievement
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    /// <summary>
    /// Уникальный программный код достижения (например, "FIRST_DAY", "WEEK_CLEAN").
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string AchievementCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public DateTime UnlockedAt { get; set; } = DateTime.Now;

    // Навигационное свойство
    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
}
