using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Patterns.Observers;

namespace FitnessApp.Tests;

public sealed class ActivityObserverTests : IDisposable
{
    private readonly TestDatabase database = new();
    private readonly ActivityPublisher publisher;

    public ActivityObserverTests()
    {
        publisher = new ActivityPublisher(
            [new AchievementObserver(database.Context), new ChallengeObserver(database.Context)]);
    }

    [Fact]
    public async Task Notify_GrantsAchievementOnce()
    {
        var user = database.AddUser();
        database.AddSession(user);
        await NotifyAsync(user);
        database.AddSession(user);
        await NotifyAsync(user);

        var earned = Assert.Single(database.Context.UserAchievements);
        var notification = Assert.Single(database.Context.Notifications);
        Assert.Equal(1, earned.AchievementId);
        Assert.Equal(NotificationType.Achievement, notification.Type);
    }

    [Fact]
    public async Task Notify_UpdatesChallengeInBothDirections()
    {
        var user = database.AddUser();
        var participation = JoinChallenge(user, 2);
        database.AddSession(user, daysAgo: 20);
        database.AddSession(user);
        var last = database.AddSession(user);

        await NotifyAsync(user);
        Assert.Equal(2, participation.Progress);
        Assert.NotNull(participation.CompletedAt);

        database.Context.WorkoutSessions.Remove(last);
        await database.Context.SaveChangesAsync(CancellationToken.None);
        await NotifyAsync(user);
        Assert.Equal(1, participation.Progress);
        Assert.Null(participation.CompletedAt);
    }

    public void Dispose() => database.Dispose();

    private ChallengeParticipant JoinChallenge(User user, int target)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var participation = new ChallengeParticipant
        {
            UserId = user.Id,
            Challenge = new Challenge
            {
                Title = "Челендж",
                Description = "Опис",
                Metric = ActivityMetric.WorkoutsCompleted,
                TargetValue = target,
                StartDate = today.AddDays(-5),
                EndDate = today.AddDays(5)
            }
        };
        database.Context.ChallengeParticipants.Add(participation);
        database.Context.SaveChanges();

        return participation;
    }

    private async Task NotifyAsync(User user)
    {
        await publisher.NotifyAsync(user.Id, CancellationToken.None);
        await database.Context.SaveChangesAsync(CancellationToken.None);
    }
}
