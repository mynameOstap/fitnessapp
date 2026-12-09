using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Patterns.Factories;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class WorkoutService(AppDbContext context, WorkoutCreatorResolver creatorResolver) : IWorkoutService
{
    public async Task<IReadOnlyList<WorkoutSummaryResponse>> GetAllAsync(
        WorkoutFilter filter,
        CancellationToken cancellationToken)
    {
        var query = context.Workouts.AsNoTracking();

        if (filter.Type is { } type)
        {
            query = query.Where(workout => workout.Type == type);
        }

        if (filter.Difficulty is { } difficulty)
        {
            query = query.Where(workout => workout.Difficulty == difficulty);
        }

        if (filter.MaxDuration is { } maxDuration)
        {
            query = query.Where(workout => workout.DurationMinutes <= maxDuration);
        }

        var workouts = await query
            .OrderBy(workout => workout.Id)
            .Select(workout => new WorkoutSummaryResponse(
                workout.Id,
                workout.Title,
                workout.Description,
                workout.Type,
                workout.Difficulty,
                workout.DurationMinutes,
                workout.Exercises.Count))
            .ToListAsync(cancellationToken);

        return string.IsNullOrWhiteSpace(filter.Search)
            ? workouts
            : workouts.Where(workout => MatchesSearch(workout, filter.Search.Trim())).ToList();
    }

    public async Task<WorkoutDetailsResponse> GetAsync(int id, CancellationToken cancellationToken)
    {
        return ToResponse(await FindAsync(id, cancellationToken));
    }

    public async Task<WorkoutDetailsResponse> CreateAsync(
        SaveWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureExercisesExistAsync(request, cancellationToken);

        var workout = creatorResolver.Resolve(request.Type!.Value).Create(request);
        context.Workouts.Add(workout);
        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(workout.Id, cancellationToken);
    }

    public async Task<WorkoutDetailsResponse> UpdateAsync(
        int id,
        SaveWorkoutRequest request,
        CancellationToken cancellationToken)
    {
        var workout = await FindAsync(id, cancellationToken);
        await EnsureExercisesExistAsync(request, cancellationToken);

        var updated = creatorResolver.Resolve(request.Type!.Value).Create(request);
        workout.Title = updated.Title;
        workout.Description = updated.Description;
        workout.Type = updated.Type;
        workout.Difficulty = updated.Difficulty;
        workout.DurationMinutes = updated.DurationMinutes;
        workout.MetValue = updated.MetValue;
        ReplaceExercises(workout, updated.Exercises);

        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var workout = await FindAsync(id, cancellationToken);
        var isUsed = await context.WorkoutSessions.AnyAsync(item => item.WorkoutId == id, cancellationToken)
            || await context.ProgramWorkouts.AnyAsync(item => item.WorkoutId == id, cancellationToken);

        if (isUsed)
        {
            throw new ConflictException("Тренування вже використовується в програмах або історії користувачів.");
        }

        context.Workouts.Remove(workout);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Workout> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Workouts
            .Include(workout => workout.Exercises)
            .ThenInclude(item => item.Exercise)
            .SingleOrDefaultAsync(workout => workout.Id == id, cancellationToken)
            ?? throw new NotFoundException("Тренування не знайдено.");
    }

    private async Task EnsureExercisesExistAsync(SaveWorkoutRequest request, CancellationToken cancellationToken)
    {
        var ids = request.Exercises.Select(item => item.ExerciseId).Distinct().ToList();

        if (ids.Count != request.Exercises.Count)
        {
            throw new BusinessRuleException("Вправи в тренуванні не мають повторюватися.");
        }

        if (await context.Exercises.CountAsync(item => ids.Contains(item.Id), cancellationToken) != ids.Count)
        {
            throw new BusinessRuleException("Одну або кілька вправ не знайдено.");
        }
    }

    private static void ReplaceExercises(Workout workout, ICollection<WorkoutExercise> updated)
    {
        var existing = workout.Exercises.ToDictionary(item => item.ExerciseId);

        foreach (var item in updated)
        {
            if (existing.Remove(item.ExerciseId, out var current))
            {
                current.Order = item.Order;
                current.Sets = item.Sets;
                current.Repetitions = item.Repetitions;
                current.DurationSeconds = item.DurationSeconds;
            }
            else
            {
                workout.Exercises.Add(item);
            }
        }

        foreach (var removed in existing.Values)
        {
            workout.Exercises.Remove(removed);
        }
    }

    private static bool MatchesSearch(WorkoutSummaryResponse workout, string search)
    {
        return workout.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
            || workout.Description.Contains(search, StringComparison.OrdinalIgnoreCase);
    }

    private static WorkoutDetailsResponse ToResponse(Workout workout)
    {
        var exercises = workout.Exercises
            .OrderBy(item => item.Order)
            .Select(item => new WorkoutExerciseResponse(
                item.ExerciseId,
                item.Exercise.Name,
                item.Exercise.Description,
                item.Exercise.MuscleGroup,
                item.Order,
                item.Sets,
                item.Repetitions,
                item.DurationSeconds))
            .ToList();

        return new WorkoutDetailsResponse(
            workout.Id,
            workout.Title,
            workout.Description,
            workout.Type,
            workout.Difficulty,
            workout.DurationMinutes,
            workout.MetValue,
            exercises);
    }
}
