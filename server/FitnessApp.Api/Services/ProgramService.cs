using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Patterns.Builders;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class ProgramService(AppDbContext context, TrainingProgramDirector director) : IProgramService
{
    public async Task<IReadOnlyList<ProgramResponse>> GetAllAsync(int userId, CancellationToken cancellationToken)
    {
        var programs = await QueryPrograms(userId)
            .AsNoTracking()
            .OrderByDescending(program => program.Id)
            .ToListAsync(cancellationToken);

        return programs.Select(ToResponse).ToList();
    }

    public async Task<ProgramResponse> GetAsync(int userId, int id, CancellationToken cancellationToken)
    {
        return ToResponse(await FindAsync(userId, id, cancellationToken));
    }

    public async Task<ProgramResponse> CreateAsync(
        int userId,
        SaveProgramRequest request,
        CancellationToken cancellationToken)
    {
        var program = await BuildAsync(userId, request, cancellationToken);

        return await SaveNewAsync(program, cancellationToken);
    }

    public async Task<ProgramResponse> GenerateAsync(
        int userId,
        GenerateProgramRequest request,
        CancellationToken cancellationToken)
    {
        var library = await context.Workouts.AsNoTracking().ToListAsync(cancellationToken);
        var program = director.BuildPersonal(new TrainingProgramBuilder(), userId, request, library);

        return await SaveNewAsync(program, cancellationToken);
    }

    public async Task<ProgramResponse> UpdateAsync(
        int userId,
        int id,
        SaveProgramRequest request,
        CancellationToken cancellationToken)
    {
        var program = await FindAsync(userId, id, cancellationToken);
        var updated = await BuildAsync(userId, request, cancellationToken);

        program.Title = updated.Title;
        program.Goal = updated.Goal;
        program.Difficulty = updated.Difficulty;
        program.DurationWeeks = updated.DurationWeeks;
        program.Workouts.Clear();

        foreach (var workout in updated.Workouts)
        {
            program.Workouts.Add(workout);
        }

        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(userId, id, cancellationToken);
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken cancellationToken)
    {
        context.TrainingPrograms.Remove(await FindAsync(userId, id, cancellationToken));
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<TrainingProgram> BuildAsync(
        int userId,
        SaveProgramRequest request,
        CancellationToken cancellationToken)
    {
        var ids = request.Workouts.Select(item => item.WorkoutId).Distinct().ToList();

        if (await context.Workouts.CountAsync(item => ids.Contains(item.Id), cancellationToken) != ids.Count)
        {
            throw new BusinessRuleException("Одне або кілька тренувань не знайдено.");
        }

        var builder = new TrainingProgramBuilder()
            .ForUser(userId)
            .WithTitle(request.Title)
            .WithGoal(request.Goal!.Value)
            .WithDifficulty(request.Difficulty!.Value)
            .WithDuration(request.DurationWeeks);

        foreach (var workout in request.Workouts)
        {
            builder.AddWorkout(workout.WorkoutId, workout.DayOfWeek!.Value);
        }

        return builder.Build();
    }

    private async Task<ProgramResponse> SaveNewAsync(TrainingProgram program, CancellationToken cancellationToken)
    {
        context.TrainingPrograms.Add(program);
        await context.SaveChangesAsync(cancellationToken);

        return await GetAsync(program.UserId, program.Id, cancellationToken);
    }

    private IQueryable<TrainingProgram> QueryPrograms(int userId)
    {
        return context.TrainingPrograms
            .Include(program => program.Workouts)
            .ThenInclude(item => item.Workout)
            .Where(program => program.UserId == userId);
    }

    private async Task<TrainingProgram> FindAsync(int userId, int id, CancellationToken cancellationToken)
    {
        return await QueryPrograms(userId).SingleOrDefaultAsync(program => program.Id == id, cancellationToken)
            ?? throw new NotFoundException("Програму не знайдено.");
    }

    private static ProgramResponse ToResponse(TrainingProgram program)
    {
        var workouts = program.Workouts
            .OrderBy(item => ((int)item.DayOfWeek + 6) % 7)
            .ThenBy(item => item.Id)
            .Select(item => new ProgramWorkoutResponse(
                item.WorkoutId,
                item.Workout.Title,
                item.Workout.Type,
                item.Workout.DurationMinutes,
                item.DayOfWeek))
            .ToList();

        return new ProgramResponse(
            program.Id,
            program.Title,
            program.Goal,
            program.Difficulty,
            program.DurationWeeks,
            workouts.Sum(item => item.DurationMinutes),
            program.CreatedAt,
            workouts);
    }
}
