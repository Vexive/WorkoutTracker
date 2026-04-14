using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.Models;

public class TrainingProgram
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
}
