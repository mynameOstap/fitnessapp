using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/leaderboard")]
public class LeaderboardController(ILeaderboardService leaderboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<LeaderboardResponse>> Get(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken,
        [FromQuery] ActivityMetric metric = ActivityMetric.WorkoutsCompleted)
    {
        return Ok(await leaderboardService.GetAsync(User.GetUserId(), metric, period, cancellationToken));
    }
}
