using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

[Table("Habits")]
public class Habit
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal CostPerDay { get; set; }

    public int MinutesPerDay { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual User? User { get; set; }

    public virtual ICollection<Relapse> Relapses { get; set; } = [];


    [NotMapped]
    public int DaysClean => Math.Max(0, (DateTime.Now - StartDate).Days);

    [NotMapped]
    public decimal MoneySaved => Math.Round((decimal)Math.Max(0, (DateTime.Now - StartDate).TotalDays) * CostPerDay, 2);

    [NotMapped]
    public int MinutesSaved => (int)Math.Max(0, (DateTime.Now - StartDate).TotalDays * MinutesPerDay);
}
