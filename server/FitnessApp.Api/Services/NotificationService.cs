using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class NotificationService(AppDbContext context) : INotificationService
{
    private const int PageSize = 50;

    public async Task<NotificationListResponse> GetAllAsync(int userId, CancellationToken cancellationToken)
    {
        var query = context.Notifications.Where(item => item.UserId == userId);
        var unreadCount = await query.CountAsync(item => item.ReadAt == null, cancellationToken);
        var items = await query
            .OrderByDescending(item => item.Id)
            .Take(PageSize)
            .Select(item => new NotificationResponse(
                item.Id,
                item.Type,
                item.Title,
                item.Message,
                item.CreatedAt,
                item.ReadAt != null))
            .ToListAsync(cancellationToken);

        return new NotificationListResponse(unreadCount, items);
    }

    public async Task MarkAsReadAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var notification = await context.Notifications
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Сповіщення не знайдено.");

        notification.ReadAt ??= DateTime.UtcNow;
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkAllAsReadAsync(int userId, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        await context.Notifications
            .Where(item => item.UserId == userId && item.ReadAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(item => item.ReadAt, now),
                cancellationToken);
    }
}
