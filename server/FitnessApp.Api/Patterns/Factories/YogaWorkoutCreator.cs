using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Factories;

public class YogaWorkoutCreator : WorkoutCreator
{
    public override WorkoutType Type => WorkoutType.Yoga;

    protected override Workout CreateWorkout(SaveWorkoutRequest request)
    {
        var metValue = request.Difficulty switch
        {
            DifficultyLevel.Beginner => 2.5,
            DifficultyLevel.Intermediate => 4.0,
            _ => 5.0
        };

        return CreateWorkout(request, metValue);
    }

    protected override void ValidateExercises(IReadOnlyList<WorkoutExerciseRequest> exercises)
    {
        if (exercises.Any(item => item.DurationSeconds is null))
        {
            throw new BusinessRuleException("Усі пози йоги мають виконуватися на час.");
        }
    }
}
