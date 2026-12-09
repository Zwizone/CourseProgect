using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

/// <summary>
/// Учетная запись пользователя.
/// </summary>
[Table("Users")]
public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    // Внешний ключ для связи с таблицей Roles
    public int RoleId { get; set; }

    public bool IsBlocked { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Навигационные свойства
    [ForeignKey(nameof(RoleId))]
    public virtual Role? Role { get; set; }

    public virtual ICollection<Habit> Habits { get; set; } = [];
    public virtual ICollection<UserAchievement> Achievements { get; set; } = [];
}
