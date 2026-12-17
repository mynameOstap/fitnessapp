using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Extensions;

public static class MetricExtensions
{
    public static async Task<Dictionary<int, double>> GetMetricByUserAsync(
        this IQueryable<WorkoutSession> sessions,
        ActivityMetric metric,
        CancellationToken cancellationToken)
    {
        var groups = sessions.GroupBy(session => session.UserId);
        var scores = metric switch
        {
            ActivityMetric.CaloriesBurned => groups.Select(group =>
                new { UserId = group.Key, Value = group.Sum(session => session.CaloriesBurned) }),
            ActivityMetric.MinutesTrained => groups.Select(group =>
                new { UserId = group.Key, Value = (double)group.Sum(session => session.DurationMinutes) }),
            ActivityMetric.ExercisesCompleted => groups.Select(group =>
                new { UserId = group.Key, Value = (double)group.Sum(session => session.ExercisesCompleted) }),
            _ => groups.Select(group =>
                new { UserId = group.Key, Value = (double)group.Count() })
        };

        return await scores.ToDictionaryAsync(
            score => score.UserId,
            score => Math.Round(score.Value, 1),
            cancellationToken);
    }

    public static async Task<double> GetMetricAsync(
        this IQueryable<WorkoutSession> sessions,
        int userId,
        ActivityMetric metric,
        CancellationToken cancellationToken)
    {
        var scores = await sessions
            .Where(session => session.UserId == userId)
            .GetMetricByUserAsync(metric, cancellationToken);

        return scores.GetValueOrDefault(userId);
    }
}
