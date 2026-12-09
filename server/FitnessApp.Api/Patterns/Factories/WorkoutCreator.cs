using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Factories;

public abstract class WorkoutCreator
{
    public abstract WorkoutType Type { get; }

    public Workout Create(SaveWorkoutRequest request)
    {
        if (request.Exercises.Any(item => item.Repetitions.HasValue == item.DurationSeconds.HasValue))
        {
            throw new BusinessRuleException("Для кожної вправи вкажи або повторення, або тривалість.");
        }

        ValidateExercises(request.Exercises);

        var workout = CreateWorkout(request);
        workout.Exercises = request.Exercises
            .Select((item, index) => new WorkoutExercise
            {
                ExerciseId = item.ExerciseId,
                Order = index + 1,
                Sets = item.Sets,
                Repetitions = item.Repetitions,
                DurationSeconds = item.DurationSeconds
            })
            .ToList();

        return workout;
    }

    protected abstract Workout CreateWorkout(SaveWorkoutRequest request);

    protected abstract void ValidateExercises(IReadOnlyList<WorkoutExerciseRequest> exercises);

    protected Workout CreateWorkout(SaveWorkoutRequest request, double metValue)
    {
        return new Workout
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Type = Type,
            Difficulty = request.Difficulty!.Value,
            DurationMinutes = request.DurationMinutes,
            MetValue = metValue
        };
    }
}
