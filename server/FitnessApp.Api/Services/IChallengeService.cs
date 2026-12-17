using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IChallengeService
{
    Task<IReadOnlyList<ChallengeResponse>> GetAllAsync(int userId, CancellationToken cancellationToken);
    Task<ChallengeResponse> GetAsync(int userId, int id, CancellationToken cancellationToken);
    Task<ChallengeResponse> JoinAsync(int userId, int id, CancellationToken cancellationToken);
    Task LeaveAsync(int userId, int id, CancellationToken cancellationToken);
    Task<ChallengeResponse> CreateAsync(int userId, SaveChallengeRequest request, CancellationToken cancellationToken);
    Task<ChallengeResponse> UpdateAsync(int userId, int id, SaveChallengeRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
