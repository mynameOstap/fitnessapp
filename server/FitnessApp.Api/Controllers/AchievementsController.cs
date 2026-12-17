using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/achievements")]
public class AchievementsController(IAchievementService achievementService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AchievementResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await achievementService.GetAllAsync(User.GetUserId(), cancellationToken));
    }
}
