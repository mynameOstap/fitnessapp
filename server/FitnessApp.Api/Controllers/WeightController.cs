using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/weight")]
public class WeightController(IWeightService weightService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WeightResponse>>> GetAll(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return Ok(await weightService.GetAllAsync(User.GetUserId(), period, cancellationToken));
    }

    [HttpPut]
    public async Task<ActionResult<WeightResponse>> Save(
        SaveWeightRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await weightService.SaveAsync(User.GetUserId(), request, cancellationToken));
    }

    [HttpDelete("{date}")]
    public async Task<IActionResult> Delete(DateOnly date, CancellationToken cancellationToken)
    {
        await weightService.DeleteAsync(User.GetUserId(), date, cancellationToken);

        return NoContent();
    }
}
