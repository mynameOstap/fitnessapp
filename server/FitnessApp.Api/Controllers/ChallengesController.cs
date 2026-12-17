using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/challenges")]
public class ChallengesController(
    IChallengeService challengeService,
    ILeaderboardService leaderboardService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ChallengeResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await challengeService.GetAllAsync(User.GetUserId(), cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ChallengeResponse>> Get(int id, CancellationToken cancellationToken)
    {
        return Ok(await challengeService.GetAsync(User.GetUserId(), id, cancellationToken));
    }

    [HttpGet("{id:int}/leaderboard")]
    public async Task<ActionResult<LeaderboardResponse>> GetLeaderboard(int id, CancellationToken cancellationToken)
    {
        return Ok(await leaderboardService.GetForChallengeAsync(User.GetUserId(), id, cancellationToken));
    }

    [HttpPost("{id:int}/join")]
    public async Task<ActionResult<ChallengeResponse>> Join(int id, CancellationToken cancellationToken)
    {
        return Ok(await challengeService.JoinAsync(User.GetUserId(), id, cancellationToken));
    }

    [HttpDelete("{id:int}/join")]
    public async Task<IActionResult> Leave(int id, CancellationToken cancellationToken)
    {
        await challengeService.LeaveAsync(User.GetUserId(), id, cancellationToken);

        return NoContent();
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<ChallengeResponse>> Create(
        SaveChallengeRequest request,
        CancellationToken cancellationToken)
    {
        var challenge = await challengeService.CreateAsync(User.GetUserId(), request, cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = challenge.Id }, challenge);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<ChallengeResponse>> Update(
        int id,
        SaveChallengeRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await challengeService.UpdateAsync(User.GetUserId(), id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await challengeService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}
