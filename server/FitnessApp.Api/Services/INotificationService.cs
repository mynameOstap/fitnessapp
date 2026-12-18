using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface INotificationService
{
    Task<NotificationListResponse> GetAllAsync(int userId, CancellationToken cancellationToken);
    Task MarkAsReadAsync(int userId, int id, CancellationToken cancellationToken);
    Task MarkAllAsReadAsync(int userId, CancellationToken cancellationToken);
}
