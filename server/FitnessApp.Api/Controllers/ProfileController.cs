using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
public class ProfileController(IProfileService profileService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> Get(CancellationToken cancellationToken)
    {
        var profile = await profileService.GetAsync(User.GetUserId(), cancellationToken);

        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpPut]
    public async Task<ActionResult<ProfileResponse>> Update(
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var profile = await profileService.UpdateAsync(User.GetUserId(), request, cancellationToken);

        return profile is null ? NotFound() : Ok(profile);
    }
}
