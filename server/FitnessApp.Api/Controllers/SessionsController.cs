using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/sessions")]
public class SessionsController(ISessionService sessionService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SessionResponse>>> GetAll(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return Ok(await sessionService.GetAllAsync(User.GetUserId(), period, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<SessionResponse>> Create(
        CreateSessionRequest request,
        CancellationToken cancellationToken)
    {
        var session = await sessionService.CreateAsync(User.GetUserId(), request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, session);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await sessionService.DeleteAsync(User.GetUserId(), id, cancellationToken);

        return NoContent();
    }
}
