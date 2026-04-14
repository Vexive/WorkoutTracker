using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WorkoutTracker.Data;
using WorkoutTracker.DTO;
using WorkoutTracker.Models;


namespace WorkoutTracker.Controllers;

/// <summary>
/// Контроллер для управления тренировочными программами.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TrainingProgramsController : ControllerBase
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Инициализирует контроллер с контекстом базы данных.
    /// </summary>
    /// <param name="context">Контекст EF Core.</param>
    public TrainingProgramsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Возвращает список всех тренировочных программ.
    /// </summary>
    /// <returns>Список программ.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TrainingProgramReadDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TrainingProgramReadDto>>> GetAll()
    {
        var programs = await _context.TrainingPrograms
            .OrderBy(p => p.Name)
            .Select(p => new TrainingProgramReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Type = p.Type,
                IsActive = p.IsActive,
            })
            .ToListAsync();

        return Ok(programs);
    }

    /// <summary>
    /// Возвращает тренировочную программу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <returns>Программа или 404.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TrainingProgramReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TrainingProgramReadDto>> GetById(int id)
    {
        var program = await _context.TrainingPrograms.FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        return Ok(new TrainingProgramReadDto
        {
            Id = program.Id,
            Name = program.Name,
            Type = program.Type,
            IsActive = program.IsActive,
        });
    }

    /// <summary>
    /// Создаёт новую тренировочную программу.
    /// </summary>
    /// <param name="dto">Данные программы.</param>
    /// <returns>Созданная программа.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(TrainingProgramReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TrainingProgramReadDto>> Create([FromBody] TrainingProgramDto dto)
    {
        var program = new TrainingProgram
        {
            Name = dto.Name,
            Type = dto.Type,
            IsActive = dto.IsActive,
        };

        _context.TrainingPrograms.Add(program);
        await _context.SaveChangesAsync();

        var readDto = new TrainingProgramReadDto
        {
            Id = program.Id,
            Name = program.Name,
            Type = program.Type,
            IsActive = program.IsActive,
        };

        return CreatedAtAction(nameof(GetById), new { id = program.Id }, readDto);
    }

    /// <summary>
    /// Обновляет существующую тренировочную программу.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <param name="dto">Новые данные программы.</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] TrainingProgramDto dto)
    {
        var program = await _context.TrainingPrograms.FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        program.Name = dto.Name;
        program.Type = dto.Type;
        program.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Удаляет тренировочную программу по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор программы.</param>
    /// <returns>204 No Content или 404.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var program = await _context.TrainingPrograms.FindAsync(id);

        if (program is null)
        {
            return NotFound();
        }

        _context.TrainingPrograms.Remove(program);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
