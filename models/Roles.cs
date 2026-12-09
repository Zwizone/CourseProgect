using Microsoft.VisualBasic.ApplicationServices;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

/// <summary>
/// Роль пользователя в системе (Guest, User, Admin).
/// </summary>
[Table("Roles")]
public class Role
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    // Навигационное свойство: список пользователей с этой ролью
    public virtual ICollection<User> Users { get; set; } = [];
}
