using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Data;
using WorkoutTracker.DTO;
using WorkoutTracker.Models;

namespace WorkoutTracker.API.Controllers;

/// <summary>
/// Контроллер для управления выполненными активностями (тренировочными записями).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Инициализирует контроллер с контекстом базы данных.
    /// </summary>
    /// <param name="context">Контекст EF Core.</param>
    public ActivitiesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список активностей с возможностью фильтрации по дате или месяцу.
    /// </summary>
    /// <param name="date">Конкретная дата (YYYY-MM-DD). Если указана — возвращаются активности только за этот день.</param>
    /// <param name="year">Год для фильтрации по месяцу.</param>
    /// <param name="month">Месяц (1–12) для фильтрации.</param>
    /// <returns>Список активностей.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ActivityReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ActivityReadDto>>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] int? year,
        [FromQuery] int? month)
    {
        var query = _context.Activities
            .Include(a => a.Exercise)
            .ThenInclude(e => e!.TrainingProgram)
            .AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(a => a.ActivityDate == date.Value);
        }
        else if (year.HasValue && month.HasValue)
        {
            query = query.Where(a => a.ActivityDate.Year == year.Value && a.ActivityDate.Month == month.Value);
        }

        var activities = await query
            .OrderByDescending(a => a.ActivityDate)
            .ThenBy(a => a.Id)
            .Select(a => new ActivityReadDto
            {
                Id = a.Id,
                ActivityDate = a.ActivityDate,
                Minutes = a.Minutes,
                Notes = a.Notes,
                ExerciseId = a.ExerciseId,
                ExerciseName = a.Exercise!.Name,
                TrainingProgramName = a.Exercise.TrainingProgram!.Name,
                ExerciseIsActive = a.Exercise.IsActive,
            })
            .ToListAsync();

        return Ok(activities);
    }

    /// <summary>
    /// Возвращает активность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>Активность или 404.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ActivityReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActivityReadDto>> GetById(int id)
    {
        var activity = await _context.Activities
            .Include(a => a.Exercise)
            .ThenInclude(e => e!.TrainingProgram)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null)
        {
            return NotFound();
        }

        return Ok(new ActivityReadDto
        {
            Id = activity.Id,
            ActivityDate = activity.ActivityDate,
            Minutes = activity.Minutes,
            Notes = activity.Notes,
            ExerciseId = activity.ExerciseId,
            ExerciseName = activity.Exercise!.Name,
            TrainingProgramName = activity.Exercise.TrainingProgram!.Name,
            ExerciseIsActive = activity.Exercise.IsActive,
        });
    }

    /// <summary>
    /// Возвращает сводку по дню: суммарное время и цвет стикера.
    /// </summary>
    /// <param name="date">Дата (YYYY-MM-DD).</param>
    /// <returns>Сводка дня.</returns>
    [HttpGet("day-summary")]
    [ProducesResponseType(typeof(DaySummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DaySummaryDto>> GetDaySummary([FromQuery] DateOnly date)
    {
        var totalMinutes = await _context.Activities
            .Where(a => a.ActivityDate == date)
            .SumAsync(a => (int?)a.Minutes) ?? 0;

        var color = totalMinutes switch
        {
            < 30 => "yellow",
            <= 90 => "green",
            _ => "red"
        };

        return Ok(new DaySummaryDto
        {
            Date = date,
            TotalMinutes = totalMinutes
        });
    }

    /// <summary>
    /// Создаёт новую запись об активности.
    /// </summary>
    /// <param name="dto">Данные активности.</param>
    /// <returns>Созданная активность.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ActivityReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ActivityReadDto>> Create([FromBody] ActivityDto dto)
    {
        // Проверяем, что упражнение существует и активно.
        var exercise = await _context.Exercises
            .Include(e => e.TrainingProgram)
            .FirstOrDefaultAsync(e => e.Id == dto.ExerciseId);

        if (exercise is null)
        {
            return BadRequest("Упражнение с указанным идентификатором не найдено.");
        }

        if (!exercise.IsActive)
        {
            return BadRequest("Нельзя выбрать неактивное упражнение.");
        }

        // Проверяем лимит 1440 минут за день.
        var existingMinutes = await _context.Activities
            .Where(a => a.ActivityDate == dto.ActivityDate)
            .SumAsync(a => (int?)a.Minutes) ?? 0;

        if (existingMinutes + dto.Minutes > 1440)
        {
            return BadRequest($"Превышен суточный лимит 1440 минут. Уже запланировано: {existingMinutes} мин.");
        }

        var activity = new Activity
        {
            ActivityDate = dto.ActivityDate,
            Minutes = dto.Minutes,
            Notes = dto.Notes,
            ExerciseId = dto.ExerciseId,
        };

        _context.Activities.Add(activity);
        await _context.SaveChangesAsync();

        var readDto = new ActivityReadDto
        {
            Id = activity.Id,
            ActivityDate = activity.ActivityDate,
            Minutes = activity.Minutes,
            Notes = activity.Notes,
            ExerciseId = activity.ExerciseId,
            ExerciseName = exercise.Name,
            TrainingProgramName = exercise.TrainingProgram!.Name,
            ExerciseIsActive = exercise.IsActive,
        };

        return CreatedAtAction(nameof(GetById), new { id = activity.Id }, readDto);
    }

    /// <summary>
    /// Обновляет существующую активность.
    /// Если упражнение стало неактивным, поле ExerciseId изменить нельзя.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <param name="dto">Новые данные активности.</param>
    /// <returns>204 No Content или 400/404.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] ActivityDto dto)
    {
        var activity = await _context.Activities
            .Include(a => a.Exercise)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activity is null)
        {
            return NotFound();
        }

        // Если текущее упражнение неактивно, запрещаем менять поле ExerciseId.
        if (!activity.Exercise!.IsActive && activity.ExerciseId != dto.ExerciseId)
        {
            return BadRequest("Нельзя изменить упражнение для активности: текущее упражнение неактивно.");
        }

        // Если меняем упражнение — проверяем, что новое активно.
        if (activity.ExerciseId != dto.ExerciseId)
        {
            var newExercise = await _context.Exercises.FindAsync(dto.ExerciseId);
            if (newExercise is null)
            {
                return BadRequest("Упражнение с указанным идентификатором не найдено.");
            }

            if (!newExercise.IsActive)
            {
                return BadRequest("Нельзя выбрать неактивное упражнение.");
            }
        }

        // Проверяем суточный лимит (исключая текущую запись).
        var existingMinutes = await _context.Activities
            .Where(a => a.ActivityDate == dto.ActivityDate && a.Id != id)
            .SumAsync(a => (int?)a.Minutes) ?? 0;

        if (existingMinutes + dto.Minutes > 1440)
        {
            return BadRequest($"Превышен суточный лимит 1440 минут. Остаток: {1440 - existingMinutes} мин.");
        }

        activity.ActivityDate = dto.ActivityDate;
        activity.Minutes = dto.Minutes;
        activity.Notes = dto.Notes;
        activity.ExerciseId = dto.ExerciseId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаляет активность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор активности.</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var activity = await _context.Activities.FindAsync(id);

        if (activity is null)
        {
            return NotFound();
        }

        _context.Activities.Remove(activity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
