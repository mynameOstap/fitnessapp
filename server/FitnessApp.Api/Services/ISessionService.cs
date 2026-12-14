using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface ISessionService
{
    Task<IReadOnlyList<SessionResponse>> GetAllAsync(int userId, PeriodFilter period, CancellationToken cancellationToken);
    Task<SessionResponse> CreateAsync(int userId, CreateSessionRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int userId, int id, CancellationToken cancellationToken);
}
