using FitnessApp.Api.Contracts;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/workouts")]
public class WorkoutsController(IWorkoutService workoutService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<WorkoutSummaryResponse>>> GetAll(
        [FromQuery] WorkoutFilter filter,
        CancellationToken cancellationToken)
    {
        return Ok(await workoutService.GetAllAsync(filter, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<WorkoutDetailsResponse>> Get(int id, CancellationToken cancellationToken)
    {
        return Ok(await workoutService.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutDetailsResponse>> Create(
        SaveWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        var workout = await workoutService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = workout.Id }, workout);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkoutDetailsResponse>> Update(
        int id,
        SaveWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await workoutService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await workoutService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
