using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IAchievementService
{
    Task<IReadOnlyList<AchievementResponse>> GetAllAsync(int userId, CancellationToken cancellationToken);
}
