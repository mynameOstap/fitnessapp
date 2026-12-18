using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<NotificationListResponse>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await notificationService.GetAllAsync(User.GetUserId(), cancellationToken));
    }

    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        await notificationService.MarkAsReadAsync(User.GetUserId(), id, cancellationToken);

        return NoContent();
    }

    [HttpPut("read")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        await notificationService.MarkAllAsReadAsync(User.GetUserId(), cancellationToken);

        return NoContent();
    }
}
