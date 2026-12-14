using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/statistics")]
public class StatisticsController(IStatisticsService statisticsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StatisticsResponse>> Get(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return Ok(await statisticsService.GetAsync(User.GetUserId(), period, cancellationToken));
    }
}
