using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.DTO;

/// <summary>
/// DTO для создания или обновления тренировочной программы.
/// </summary>
public class TrainingProgramDto
{
    /// <summary>
    /// Название программы.
    /// </summary>
    [Required(ErrorMessage = "Название обязательно.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Тип программы (например, "Силовая", "Кардио").
    /// </summary>
    [Required(ErrorMessage = "Тип обязателен.")]
    [MaxLength(100)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Признак активности программы.
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO для чтения данных тренировочной программы.
/// </summary>
public class TrainingProgramReadDto
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Тип.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Активна ли программа.</summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO для создания или обновления упражнения.
/// </summary>
public class ExerciseDto
{
    /// <summary>
    /// Название упражнения.
    /// </summary>
    [Required(ErrorMessage = "Название обязательно.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор тренировочной программы.
    /// </summary>
    [Required(ErrorMessage = "Программа обязательна.")]
    public int TrainingProgramId { get; set; }

    /// <summary>
    /// Признак активности упражнения.
    /// </summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO для чтения данных упражнения.
/// </summary>
public class ExerciseReadDto
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Идентификатор программы.</summary>
    public int TrainingProgramId { get; set; }

    /// <summary>Название программы.</summary>
    public string TrainingProgramName { get; set; } = string.Empty;

    /// <summary>Активно ли упражнение.</summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO для создания или обновления активности.
/// </summary>
public class ActivityDto
{
    /// <summary>
    /// Дата выполнения активности (формат YYYY-MM-DD).
    /// </summary>
    [Required(ErrorMessage = "Дата обязательна.")]
    public DateOnly ActivityDate { get; set; }

    /// <summary>
    /// Количество минут (от 1 до 1440).
    /// </summary>
    [Required]
    [Range(1, 1440, ErrorMessage = "Количество минут должно быть от 1 до 1440.")]
    public int Minutes { get; set; }

    /// <summary>
    /// Примечания.
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>
    /// Идентификатор упражнения.
    /// </summary>
    [Required(ErrorMessage = "Упражнение обязательно.")]
    public int ExerciseId { get; set; }
}

/// <summary>
/// DTO для чтения данных активности.
/// </summary>
public class ActivityReadDto
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Дата активности.</summary>
    public DateOnly ActivityDate { get; set; }

    /// <summary>Количество минут.</summary>
    public int Minutes { get; set; }

    /// <summary>Примечания.</summary>
    public string? Notes { get; set; }

    /// <summary>Идентификатор упражнения.</summary>
    public int ExerciseId { get; set; }

    /// <summary>Название упражнения.</summary>
    public string ExerciseName { get; set; } = string.Empty;

    /// <summary>Название программы.</summary>
    public string TrainingProgramName { get; set; } = string.Empty;

    /// <summary>Активно ли упражнение.</summary>
    public bool ExerciseIsActive { get; set; }
}

/// <summary>
/// DTO со сводкой активности за день.
/// </summary>
public class DaySummaryDto
{
    /// <summary>Дата.</summary>
    public DateOnly Date { get; set; }

    /// <summary>Суммарное количество минут за день.</summary>
    public int TotalMinutes { get; set; }
}
