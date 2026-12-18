using FitnessApp.Api.Data;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Patterns.Observers;

public class AchievementObserver(AppDbContext context) : IActivityObserver
{
    public async Task OnActivityChangedAsync(int userId, CancellationToken cancellationToken)
    {
        var available = await context.Achievements
            .Where(achievement => !context.UserAchievements
                .Any(earned => earned.UserId == userId && earned.AchievementId == achievement.Id))
            .ToListAsync(cancellationToken);

        foreach (var group in available.GroupBy(achievement => achievement.Metric))
        {
            var value = await context.WorkoutSessions.GetMetricAsync(userId, group.Key, cancellationToken);

            foreach (var achievement in group.Where(item => value >= item.Threshold))
            {
                context.UserAchievements.Add(new UserAchievement
                {
                    UserId = userId,
                    AchievementId = achievement.Id
                });
                context.Notifications.Add(new Notification
                {
                    UserId = userId,
                    Type = NotificationType.Achievement,
                    Title = $"Нове досягнення: {achievement.Title}",
                    Message = achievement.Description
                });
            }
        }
    }
}
