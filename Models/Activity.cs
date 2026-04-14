using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkoutTracker.Models;

public class Activity
{

    public int Id { get; set; }

    [Required]
    public DateOnly ActivityDate { get; set; }

    [Required]
    [Range(1, 1440)]
    public int Minutes { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Required]
    public int ExerciseId { get; set; }

    [ForeignKey(nameof(ExerciseId))]
    public Exercise? Exercise { get; set; }
}
