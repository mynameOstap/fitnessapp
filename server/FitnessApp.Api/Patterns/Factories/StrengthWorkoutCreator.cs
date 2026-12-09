using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Factories;

public class StrengthWorkoutCreator : WorkoutCreator
{
    public override WorkoutType Type => WorkoutType.Strength;

    protected override Workout CreateWorkout(SaveWorkoutRequest request)
    {
        var metValue = request.Difficulty switch
        {
            DifficultyLevel.Beginner => 3.5,
            DifficultyLevel.Intermediate => 5.0,
            _ => 6.0
        };

        return CreateWorkout(request, metValue);
    }

    protected override void ValidateExercises(IReadOnlyList<WorkoutExerciseRequest> exercises)
    {
        if (exercises.All(item => item.Repetitions is null))
        {
            throw new BusinessRuleException("Силове тренування має містити хоча б одну вправу на повторення.");
        }
    }
}
