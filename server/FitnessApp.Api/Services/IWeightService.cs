using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IWeightService
{
    Task<IReadOnlyList<WeightResponse>> GetAllAsync(int userId, PeriodFilter period, CancellationToken cancellationToken);
    Task<WeightResponse> SaveAsync(int userId, SaveWeightRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int userId, DateOnly date, CancellationToken cancellationToken);
}
