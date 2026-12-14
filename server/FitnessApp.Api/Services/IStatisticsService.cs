using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IStatisticsService
{
    Task<StatisticsResponse> GetAsync(int userId, PeriodFilter period, CancellationToken cancellationToken);
}
