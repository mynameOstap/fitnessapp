using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class AchievementService(AppDbContext context) : IAchievementService
{
    public async Task<IReadOnlyList<AchievementResponse>> GetAllAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var achievements = await context.Achievements
            .AsNoTracking()
            .OrderBy(achievement => achievement.Id)
            .ToListAsync(cancellationToken);
        var earned = await context.UserAchievements
            .Where(item => item.UserId == userId)
            .ToDictionaryAsync(item => item.AchievementId, item => item.EarnedAt, cancellationToken);

        var progress = new Dictionary<ActivityMetric, double>();

        foreach (var metric in achievements.Select(achievement => achievement.Metric).Distinct())
        {
            progress[metric] = await context.WorkoutSessions.GetMetricAsync(userId, metric, cancellationToken);
        }

        return achievements
            .Select(achievement => new AchievementResponse(
                achievement.Id,
                achievement.Title,
                achievement.Description,
                achievement.Metric,
                achievement.Threshold,
                progress[achievement.Metric],
                earned.TryGetValue(achievement.Id, out var earnedAt) ? earnedAt : null))
            .ToList();
    }
}
