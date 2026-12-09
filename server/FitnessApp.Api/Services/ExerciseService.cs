using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class ExerciseService(AppDbContext context) : IExerciseService
{
    public async Task<IReadOnlyList<ExerciseResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await context.Exercises
            .OrderBy(item => item.Id)
            .Select(item => new ExerciseResponse(item.Id, item.Name, item.Description, item.MuscleGroup))
            .ToListAsync(cancellationToken);
    }

    public async Task<ExerciseResponse> CreateAsync(
        SaveExerciseRequest request,
        CancellationToken cancellationToken)
    {
        var exercise = new Exercise
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            MuscleGroup = request.MuscleGroup.Trim()
        };

        context.Exercises.Add(exercise);
        await context.SaveChangesAsync(cancellationToken);

        return ToResponse(exercise);
    }

    public async Task<ExerciseResponse> UpdateAsync(
        int id,
        SaveExerciseRequest request,
        CancellationToken cancellationToken)
    {
        var exercise = await FindAsync(id, cancellationToken);
        exercise.Name = request.Name.Trim();
        exercise.Description = request.Description.Trim();
        exercise.MuscleGroup = request.MuscleGroup.Trim();

        await context.SaveChangesAsync(cancellationToken);

        return ToResponse(exercise);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var exercise = await FindAsync(id, cancellationToken);

        if (await context.WorkoutExercises.AnyAsync(item => item.ExerciseId == id, cancellationToken))
        {
            throw new ConflictException("Вправа використовується в тренуваннях.");
        }

        context.Exercises.Remove(exercise);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Exercise> FindAsync(int id, CancellationToken cancellationToken)
    {
        return await context.Exercises.SingleOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new NotFoundException("Вправу не знайдено.");
    }

    private static ExerciseResponse ToResponse(Exercise exercise)
    {
        return new ExerciseResponse(exercise.Id, exercise.Name, exercise.Description, exercise.MuscleGroup);
    }
}
