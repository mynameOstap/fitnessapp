using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Patterns.Observers;
using FitnessApp.Api.Patterns.Strategies;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class SessionService(
    AppDbContext context,
    CalorieCalculator calorieCalculator,
    ActivityPublisher activityPublisher) : ISessionService
{
    public async Task<IReadOnlyList<SessionResponse>> GetAllAsync(
        int userId,
        PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return await context.WorkoutSessions
            .Where(session => session.UserId == userId)
            .InPeriod(period)
            .OrderByDescending(session => session.CompletedAt)
            .Select(session => new SessionResponse(
                session.Id,
                session.WorkoutId,
                session.Workout.Title,
                session.Workout.Type,
                session.CompletedAt,
                session.DurationMinutes,
                session.ExercisesCompleted,
                session.CaloriesBurned))
            .ToListAsync(cancellationToken);
    }

    public async Task<SessionResponse> CreateAsync(
        int userId,
        CreateSessionRequest request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.SingleOrDefaultAsync(item => item.Id == userId, cancellationToken)
            ?? throw new NotFoundException("Користувача не знайдено.");
        var workout = await context.Workouts
            .Include(item => item.Exercises)
            .SingleOrDefaultAsync(item => item.Id == request.WorkoutId, cancellationToken)
            ?? throw new BusinessRuleException("Тренування не знайдено.");

        if (request.ExercisesCompleted > workout.Exercises.Count)
        {
            throw new BusinessRuleException($"У цьому тренуванні лише {workout.Exercises.Count} вправ.");
        }

        var session = new WorkoutSession
        {
            UserId = userId,
            WorkoutId = workout.Id,
            CompletedAt = request.CompletedAt?.UtcDateTime ?? DateTime.UtcNow,
            DurationMinutes = request.DurationMinutes,
            ExercisesCompleted = request.ExercisesCompleted,
            CaloriesBurned = calorieCalculator.Calculate(user, workout.MetValue, request.DurationMinutes)
        };

        context.WorkoutSessions.Add(session);
        await SaveAndNotifyAsync(userId, cancellationToken);

        return new SessionResponse(
            session.Id,
            workout.Id,
            workout.Title,
            workout.Type,
            session.CompletedAt,
            session.DurationMinutes,
            session.ExercisesCompleted,
            session.CaloriesBurned);
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken cancellationToken)
    {
        var session = await context.WorkoutSessions
            .SingleOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Запис про тренування не знайдено.");

        context.WorkoutSessions.Remove(session);
        await SaveAndNotifyAsync(userId, cancellationToken);
    }

    private async Task SaveAndNotifyAsync(int userId, CancellationToken cancellationToken)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
        await activityPublisher.NotifyAsync(userId, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}
