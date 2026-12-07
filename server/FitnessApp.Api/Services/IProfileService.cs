using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IProfileService
{
    Task<ProfileResponse?> GetAsync(int userId, CancellationToken cancellationToken);
    Task<ProfileResponse?> UpdateAsync(int userId, UpdateProfileRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserSummaryResponse>> GetUsersAsync(CancellationToken cancellationToken);
}
