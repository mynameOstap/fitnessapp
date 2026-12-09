using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Factories;

public class CardioWorkoutCreator : WorkoutCreator
{
    public override WorkoutType Type => WorkoutType.Cardio;

    protected override Workout CreateWorkout(SaveWorkoutRequest request)
    {
        var metValue = request.Difficulty switch
        {
            DifficultyLevel.Beginner => 5.0,
            DifficultyLevel.Intermediate => 6.5,
            _ => 8.0
        };

        return CreateWorkout(request, metValue);
    }

    protected override void ValidateExercises(IReadOnlyList<WorkoutExerciseRequest> exercises)
    {
        if (exercises.All(item => item.DurationSeconds is null))
        {
            throw new BusinessRuleException("Кардіо має містити хоча б одну вправу на час.");
        }
    }
}
