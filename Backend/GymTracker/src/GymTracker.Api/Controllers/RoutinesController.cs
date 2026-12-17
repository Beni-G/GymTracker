using GymTracker.Api.Contracts.Routines;
using GymTracker.Api.Extensions;
using GymTracker.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public sealed class RoutinesController(RoutineService routineService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoutineResponse>>> GetAll(
        [FromQuery] bool includeArchived = false,
        CancellationToken cancellationToken = default)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var routines = await routineService.GetAllAsync(userId, includeArchived, cancellationToken);
        return Ok(routines);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<RoutineResponse>> GetById(
        long id,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var routine = await routineService.GetByIdAsync(userId, id, cancellationToken);
        return routine is null ? NotFound() : Ok(routine);
    }

    [HttpPost]
    public async Task<ActionResult<RoutineResponse>> Create(
        [FromBody] CreateRoutineRequest request,
        CancellationToken cancellationToken)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var created = await routineService.CreateAsync(userId, request, cancellationToken);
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
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var updated = await routineService.UpdateAsync(userId, id, request, cancellationToken);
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
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var deleted = await routineService.DeleteAsync(userId, id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

}