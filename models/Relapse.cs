using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

/// <summary>
/// Запись о срыве и сбросе счетчика привычки.
/// </summary>
[Table("Relapses")]
public class Relapse
{
    [Key]
    public int Id { get; set; }

    public int HabitId { get; set; }

    public DateTime RelapseDate { get; set; } = DateTime.Now;

    [MaxLength(500)]
    public string? Reason { get; set; }

    /// <summary>
    /// Сколько дней пользователь продержался до этого срыва.
    /// </summary>
    public int DaysLasted { get; set; }

    // Навигационное свойство
    [ForeignKey(nameof(HabitId))]
    public virtual Habit? Habit { get; set; }
}
