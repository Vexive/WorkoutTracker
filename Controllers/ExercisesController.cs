using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Data;
using WorkoutTracker.DTO;
using WorkoutTracker.Models;

namespace WorkoutTracker.API.Controllers;

/// <summary>
/// Контроллер для управления упражнениями.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ExercisesController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Инициализирует контроллер с контекстом базы данных.
    /// </summary>
    /// <param name="context">Контекст EF Core.</param>
    public ExercisesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список всех упражнений.
    /// </summary>
    /// <param name="activeOnly">Если true — вернуть только активные упражнения.</param>
    /// <returns>Список упражнений.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ExerciseReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ExerciseReadDto>>> GetAll([FromQuery] bool? activeOnly)
    {
        var query = _context.Exercises
            .Include(e => e.TrainingProgram)
            .AsQueryable();

        if (activeOnly == true)
        {
            query = query.Where(e => e.IsActive);
        }

        var exercises = await query
            .OrderBy(e => e.Name)
            .Select(e => new ExerciseReadDto
            {
                Id = e.Id,
                Name = e.Name,
                TrainingProgramId = e.TrainingProgramId,
                TrainingProgramName = e.TrainingProgram!.Name,
                IsActive = e.IsActive,
            })
            .ToListAsync();

        return Ok(exercises);
    }

    /// <summary>
    /// Возвращает упражнение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <returns>Упражнение или 404.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExerciseReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExerciseReadDto>> GetById(int id)
    {
        var exercise = await _context.Exercises
            .Include(e => e.TrainingProgram)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exercise is null)
        {
            return NotFound();
        }

        return Ok(new ExerciseReadDto
        {
            Id = exercise.Id,
            Name = exercise.Name,
            TrainingProgramId = exercise.TrainingProgramId,
            TrainingProgramName = exercise.TrainingProgram!.Name,
            IsActive = exercise.IsActive,
        });
    }

    /// <summary>
    /// Создаёт новое упражнение.
    /// </summary>
    /// <param name="dto">Данные упражнения.</param>
    /// <returns>Созданное упражнение.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ExerciseReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExerciseReadDto>> Create([FromBody] ExerciseDto dto)
    {
        var programExists = await _context.TrainingPrograms.AnyAsync(p => p.Id == dto.TrainingProgramId);
        if (!programExists)
        {
            return BadRequest("Тренировочная программа с указанным идентификатором не найдена.");
        }

        var exercise = new Exercise
        {
            Name = dto.Name,
            TrainingProgramId = dto.TrainingProgramId,
            IsActive = dto.IsActive,
        };

        _context.Exercises.Add(exercise);
        await _context.SaveChangesAsync();

        await _context.Entry(exercise).Reference(e => e.TrainingProgram).LoadAsync();

        var readDto = new ExerciseReadDto
        {
            Id = exercise.Id,
            Name = exercise.Name,
            TrainingProgramId = exercise.TrainingProgramId,
            TrainingProgramName = exercise.TrainingProgram!.Name,
            IsActive = exercise.IsActive,
        };

        return CreatedAtAction(nameof(GetById), new { id = exercise.Id }, readDto);
    }

    /// <summary>
    /// Обновляет существующее упражнение.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <param name="dto">Новые данные упражнения.</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] ExerciseDto dto)
    {
        var exercise = await _context.Exercises.FindAsync(id);

        if (exercise is null)
        {
            return NotFound();
        }

        var programExists = await _context.TrainingPrograms.AnyAsync(p => p.Id == dto.TrainingProgramId);
        if (!programExists)
        {
            return BadRequest("Тренировочная программа с указанным идентификатором не найдена.");
        }

        exercise.Name = dto.Name;
        exercise.TrainingProgramId = dto.TrainingProgramId;
        exercise.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаляет упражнение по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор упражнения.</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var exercise = await _context.Exercises.FindAsync(id);

        if (exercise is null)
        {
            return NotFound();
        }

        _context.Exercises.Remove(exercise);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
