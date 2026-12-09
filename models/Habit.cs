using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

/// <summary>
/// Вредная привычка, от которой отказывается пользователь.
/// </summary>
[Table("Habits")]
public class Habit
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Дата и время начала воздержания (или последнего срыва).
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Затраты денег на привычку в день (руб.).
    /// </summary>
    [Column(TypeName = "decimal(10, 2)")]
    public decimal CostPerDay { get; set; }

    /// <summary>
    /// Затраты времени на привычку в день (в минутах).
    /// </summary>
    public int MinutesPerDay { get; set; }

    // Навигационные свойства
    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }

    public virtual ICollection<Relapse> Relapses { get; set; } = [];

    // --- Вычисляемые свойства (не сохраняются в БД) ---

    /// <summary>
    /// Количество полных дней без вредной привычки.
    /// </summary>
    [NotMapped]
    public int DaysClean => Math.Max(0, (DateTime.Now - StartDate).Days);

    /// <summary>
    /// Общая сумма сэкономленных денег за текущий период воздержания.
    /// </summary>
    [NotMapped]
    public decimal MoneySaved => Math.Round((decimal)Math.Max(0, (DateTime.Now - StartDate).TotalDays) * CostPerDay, 2);

    /// <summary>
    /// Общее количество сэкономленных минут.
    /// </summary>
    [NotMapped]
    public int MinutesSaved => (int)Math.Max(0, (DateTime.Now - StartDate).TotalDays * MinutesPerDay);
}
