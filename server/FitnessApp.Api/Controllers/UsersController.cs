using FitnessApp.Api.Contracts;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize(Roles = nameof(UserRole.Admin))]
[Route("api/users")]
public class UsersController(IProfileService profileService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserSummaryResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await profileService.GetUsersAsync(cancellationToken));
    }
}
