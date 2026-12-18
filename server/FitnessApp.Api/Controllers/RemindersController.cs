using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reminders")]
public class RemindersController(IReminderService reminderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReminderResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await reminderService.GetAllAsync(User.GetUserId(), cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ReminderResponse>> Create(
        SaveReminderRequest request,
        CancellationToken cancellationToken)
    {
        var reminder = await reminderService.CreateAsync(User.GetUserId(), request, cancellationToken);

        return StatusCode(StatusCodes.Status201Created, reminder);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReminderResponse>> Update(
        int id,
        SaveReminderRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await reminderService.UpdateAsync(User.GetUserId(), id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await reminderService.DeleteAsync(User.GetUserId(), id, cancellationToken);

        return NoContent();
    }
}
