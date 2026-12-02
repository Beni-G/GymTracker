using GymTracker.Api.Contracts.Exercises;
using GymTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ExercisesController(ExerciseService exerciseService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExerciseResponse>>> GetAll(
        [FromQuery] long? categoryId,
        CancellationToken cancellationToken)
    {
        var exercises = await exerciseService.GetAllAsync(categoryId, cancellationToken);
        return Ok(exercises);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ExerciseResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var exercise = await exerciseService.GetByIdAsync(id, cancellationToken);
        return exercise is null ? NotFound() : Ok(exercise);
    }

    [HttpPost]
    public async Task<ActionResult<ExerciseResponse>> Create(
        [FromBody] CreateExerciseRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var created = await exerciseService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<ExerciseResponse>> Update(
        long id,
        [FromBody] UpdateExerciseRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await exerciseService.UpdateAsync(id, request, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var deleted = await exerciseService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}