using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class LeaderboardService(AppDbContext context) : ILeaderboardService
{
    private const int TopSize = 20;

    public async Task<LeaderboardResponse> GetAsync(
        int userId,
        ActivityMetric metric,
        PeriodFilter period,
        CancellationToken cancellationToken)
    {
        var scores = await context.WorkoutSessions
            .InPeriod(period)
            .GetMetricByUserAsync(metric, cancellationToken);

        return await BuildAsync(userId, scores, cancellationToken);
    }

    public async Task<LeaderboardResponse> GetForChallengeAsync(
        int userId,
        int challengeId,
        CancellationToken cancellationToken)
    {
        if (!await context.Challenges.AnyAsync(challenge => challenge.Id == challengeId, cancellationToken))
        {
            throw new NotFoundException("Челендж не знайдено.");
        }

        var scores = await context.ChallengeParticipants
            .Where(item => item.ChallengeId == challengeId)
            .ToDictionaryAsync(item => item.UserId, item => item.Progress, cancellationToken);

        return await BuildAsync(userId, scores, cancellationToken);
    }

    private async Task<LeaderboardResponse> BuildAsync(
        int userId,
        Dictionary<int, double> scores,
        CancellationToken cancellationToken)
    {
        var names = await context.Users
            .Where(user => scores.Keys.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => user.Name, cancellationToken);

        var entries = new List<LeaderboardEntry>();
        LeaderboardEntry? currentUser = null;

        foreach (var (id, value) in scores.OrderByDescending(score => score.Value).ThenBy(score => score.Key))
        {
            var rank = entries.Count > 0 && entries[^1].Value == value ? entries[^1].Rank : entries.Count + 1;
            var entry = new LeaderboardEntry(rank, names[id], value, id == userId);
            entries.Add(entry);

            if (entry.IsCurrentUser)
            {
                currentUser = entry;
            }
        }

        return new LeaderboardResponse(entries.Take(TopSize).ToList(), currentUser);
    }
}
