using GymTracker.Api.Contracts.WorkoutSessions;
using GymTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WorkoutSessionsController(WorkoutSessionService workoutSessionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WorkoutSessionResponse>>> GetByDateRange(
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var sessions = await workoutSessionService.GetByDateRangeAsync(fromDate, toDate, cancellationToken);
        return Ok(sessions);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<WorkoutSessionResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var session = await workoutSessionService.GetByIdAsync(id, cancellationToken);
        return session is null ? NotFound() : Ok(session);
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutSessionResponse>> Create(
        [FromBody] CreateWorkoutSessionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var created = await workoutSessionService.CreateAsync(request, cancellationToken);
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
    public async Task<ActionResult<WorkoutSessionResponse>> Update(
        long id,
        [FromBody] UpdateWorkoutSessionRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await workoutSessionService.UpdateAsync(id, request, cancellationToken);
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
        var deleted = await workoutSessionService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}