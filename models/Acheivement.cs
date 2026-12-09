using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

[Table("UserAchievements")]
public class UserAchievement
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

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

    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }
}
