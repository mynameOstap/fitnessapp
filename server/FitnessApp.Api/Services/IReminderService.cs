using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IReminderService
{
    Task<IReadOnlyList<ReminderResponse>> GetAllAsync(int userId, CancellationToken cancellationToken);
    Task<ReminderResponse> CreateAsync(int userId, SaveReminderRequest request, CancellationToken cancellationToken);
    Task<ReminderResponse> UpdateAsync(int userId, int id, SaveReminderRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int userId, int id, CancellationToken cancellationToken);
}
