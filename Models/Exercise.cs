using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WorkoutTracker.Models;

public class Exercise
{

    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int TrainingProgramId { get; set; }

    [ForeignKey(nameof(TrainingProgramId))]
    public TrainingProgram? TrainingProgram { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
