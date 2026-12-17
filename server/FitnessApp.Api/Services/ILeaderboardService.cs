using FitnessApp.Api.Contracts;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Services;

public interface ILeaderboardService
{
    Task<LeaderboardResponse> GetAsync(
        int userId,
        ActivityMetric metric,
        PeriodFilter period,
        CancellationToken cancellationToken);

    Task<LeaderboardResponse> GetForChallengeAsync(int userId, int challengeId, CancellationToken cancellationToken);
}
