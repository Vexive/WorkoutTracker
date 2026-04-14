using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Models;


namespace WorkoutTracker.Data;

public class AppDbContext : DbContext
{
    /// <summary>
    /// Инициализирует контекст с переданными параметрами.
    /// </summary>
    /// <param name="options">Параметры контекста EF Core.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Таблица тренировочных программ.
    /// </summary>
    public DbSet<TrainingProgram> TrainingPrograms => Set<TrainingProgram>();

    /// <summary>
    /// Таблица упражнений.
    /// </summary>
    public DbSet<Exercise> Exercises => Set<Exercise>();

    /// <summary>
    /// Таблица выполненных активностей.
    /// </summary>
    public DbSet<Activity> Activities => Set<Activity>();

    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Индекс для быстрого поиска активностей по дате.
        modelBuilder.Entity<Activity>()
            .HasIndex(a => a.ActivityDate);

        // Каскадное удаление: удаление программы → удаление её упражнений.
        modelBuilder.Entity<Exercise>()
            .HasOne(e => e.TrainingProgram)
            .WithMany(p => p.Exercises)
            .HasForeignKey(e => e.TrainingProgramId)
            .OnDelete(DeleteBehavior.Cascade);

        // При удалении упражнения связанные активности тоже удаляются.
        modelBuilder.Entity<Activity>()
            .HasOne(a => a.Exercise)
            .WithMany(e => e.Activities)
            .HasForeignKey(a => a.ExerciseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
