using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Extensions;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Patterns.Observers;

public class ChallengeObserver(AppDbContext context) : IActivityObserver
{
    public async Task OnActivityChangedAsync(int userId, CancellationToken cancellationToken)
    {
        var participations = await context.ChallengeParticipants
            .Include(item => item.Challenge)
            .Where(item => item.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var participation in participations)
        {
            var challenge = participation.Challenge;
            var progress = await context.WorkoutSessions
                .InPeriod(new PeriodFilter(challenge.StartDate, challenge.EndDate))
                .GetMetricAsync(userId, challenge.Metric, cancellationToken);

            participation.UpdateProgress(progress);
        }
    }
}
