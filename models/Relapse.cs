using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HabitTracker.Models;

[Table("Relapses")]
public class Relapse
{
    [Key]
    public int Id { get; set; }

    public int HabitId { get; set; }

    public DateTime RelapseDate { get; set; } = DateTime.Now;

    [MaxLength(500)]
    public string? Reason { get; set; }

    public int DaysLasted { get; set; }

    [ForeignKey(nameof(HabitId))]
    public virtual Habit? Habit { get; set; }
}
