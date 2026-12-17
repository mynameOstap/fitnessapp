using System.Linq.Expressions;
using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class ChallengeService(AppDbContext context) : IChallengeService
{
    public async Task<IReadOnlyList<ChallengeResponse>> GetAllAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return await context.Challenges
            .OrderByDescending(challenge => challenge.EndDate)
            .ThenBy(challenge => challenge.Id)
            .Select(ToResponse(userId))
            .ToListAsync(cancellationToken);
    }

    public async Task<ChallengeResponse> GetAsync(int userId, int id, CancellationToken cancellationToken)
    {
        return await context.Challenges
            .Where(challenge => challenge.Id == id)
            .Select(ToResponse(userId))
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Челендж не знайдено.");
    }

    public async Task<ChallengeResponse> JoinAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var challenge = await FindAsync(id, cancellationToken);

        if (challenge.EndDate < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ConflictException("Челендж уже завершився.");
        }

        if (challenge.Participants.Any(item => item.UserId == userId))
        {
            throw new ConflictException("Ти вже береш участь у цьому челенджі.");
        }

        challenge.Participants.Add(new ChallengeParticipant
        {
            UserId = userId,
            ChallengeId = id,
            Challenge = challenge
        });
        await RecalculateAsync(challenge, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, id, cancellationToken);
    }

    public async Task LeaveAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var participant = await context.ChallengeParticipants
            .SingleOrDefaultAsync(item => item.ChallengeId == id && item.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Ти не береш участі в цьому челенджі.");

        context.ChallengeParticipants.Remove(participant);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<ChallengeResponse> CreateAsync(
        int userId,
        SaveChallengeRequest request,
        CancellationToken cancellationToken)
    {
        var challenge = new Challenge { Title = string.Empty, Description = string.Empty };
        Apply(challenge, request);

        context.Challenges.Add(challenge);
        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, challenge.Id, cancellationToken);
    }

    public async Task<ChallengeResponse> UpdateAsync(
        int userId,
        int id,
        SaveChallengeRequest request,
        CancellationToken cancellationToken)
    {
        var challenge = await FindAsync(id, cancellationToken);
        Apply(challenge, request);
        await RecalculateAsync(challenge, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        context.Challenges.Remove(await FindAsync(id, cancellationToken));
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Challenge> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Challenges
            .Include(challenge => challenge.Participants)
            .SingleOrDefaultAsync(challenge => challenge.Id == id, cancellationToken)
            ?? throw new NotFoundException("Челендж не знайдено.");
    }

    private async Task RecalculateAsync(Challenge challenge, CancellationToken cancellationToken)
    {
        var scores = await context.WorkoutSessions
            .InPeriod(new PeriodFilter(challenge.StartDate, challenge.EndDate))
            .GetMetricByUserAsync(challenge.Metric, cancellationToken);

        foreach (var participant in challenge.Participants)
        {
            participant.UpdateProgress(scores.GetValueOrDefault(participant.UserId));
        }
    }

    private static void Apply(Challenge challenge, SaveChallengeRequest request)
    {
        challenge.Title = request.Title.Trim();
        challenge.Description = request.Description.Trim();
        challenge.Metric = request.Metric!.Value;
        challenge.TargetValue = request.TargetValue;
        challenge.StartDate = request.StartDate!.Value;
        challenge.EndDate = request.EndDate!.Value;
    }

    private static Expression<Func<Challenge, ChallengeResponse>> ToResponse(int userId)
    {
        return challenge => new ChallengeResponse(
            challenge.Id,
            challenge.Title,
            challenge.Description,
            challenge.Metric,
            challenge.TargetValue,
            challenge.StartDate,
            challenge.EndDate,
            challenge.Participants.Count,
            challenge.Participants.Any(item => item.UserId == userId),
            challenge.Participants
                .Where(item => item.UserId == userId)
                .Select(item => item.Progress)
                .FirstOrDefault(),
            challenge.Participants
                .Where(item => item.UserId == userId)
                .Select(item => item.CompletedAt)
                .FirstOrDefault());
    }
}
