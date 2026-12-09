using FitnessApp.Api.Contracts;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/exercises")]
public class ExercisesController(IExerciseService exerciseService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<ExerciseResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await exerciseService.GetAllAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ExerciseResponse>> Create(
        SaveExerciseRequest request,
        CancellationToken cancellationToken)
    {
        var exercise = await exerciseService.CreateAsync(request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, exercise);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExerciseResponse>> Update(
        int id,
        SaveExerciseRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await exerciseService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await exerciseService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
