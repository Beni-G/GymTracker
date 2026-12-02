using GymTracker.Api.Contracts.Routines;
using GymTracker.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class RoutinesController(RoutineService routineService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoutineResponse>>> GetAll(
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        var routines = await routineService.GetAllAsync(includeArchived, cancellationToken);
        return Ok(routines);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RoutineResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        var routine = await routineService.GetByIdAsync(id, cancellationToken);
        return routine is null ? NotFound() : Ok(routine);
    }

    [HttpPost]
    public async Task<ActionResult<RoutineResponse>> Create(
        [FromBody] CreateRoutineRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var created = await routineService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<RoutineResponse>> Update(
        long id,
        [FromBody] UpdateRoutineRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var updated = await routineService.UpdateAsync(id, request, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        var deleted = await routineService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}