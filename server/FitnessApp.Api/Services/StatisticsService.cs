using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public class StatisticsService(ISessionService sessionService, IWeightService weightService) : IStatisticsService
{
    public async Task<StatisticsResponse> GetAsync(
        int userId,
        PeriodFilter period,
        CancellationToken cancellationToken)
    {
        var sessions = await sessionService.GetAllAsync(userId, period, cancellationToken);
        var weights = await weightService.GetAllAsync(userId, period, cancellationToken);

        var byType = sessions
            .GroupBy(session => session.Type)
            .OrderBy(group => group.Key)
            .Select(group => new TypeStatisticsResponse(
                group.Key,
                group.Count(),
                group.Sum(session => session.DurationMinutes),
                Math.Round(group.Sum(session => session.CaloriesBurned), 1)))
            .ToList();

        double? weightChange = weights.Count < 2
            ? null
            : Math.Round(weights[^1].WeightKg - weights[0].WeightKg, 1);

        return new StatisticsResponse(
            sessions.Count,
            sessions.Sum(session => session.DurationMinutes),
            sessions.Sum(session => session.ExercisesCompleted),
            Math.Round(sessions.Sum(session => session.CaloriesBurned), 1),
            weightChange,
            byType);
    }
}
