using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Patterns.Factories;

namespace FitnessApp.Tests;

public class WorkoutCreatorTests
{
    private static readonly WorkoutExerciseRequest Timed = new(1, 3, null, 60);
    private static readonly WorkoutExerciseRequest Repeated = new(2, 3, 12, null);

    private readonly WorkoutCreatorResolver resolver = new(
        [new CardioWorkoutCreator(), new StrengthWorkoutCreator(), new YogaWorkoutCreator()]);

    [Theory]
    [InlineData(WorkoutType.Cardio, DifficultyLevel.Beginner, 5.0)]
    [InlineData(WorkoutType.Cardio, DifficultyLevel.Advanced, 8.0)]
    [InlineData(WorkoutType.Yoga, DifficultyLevel.Intermediate, 4.0)]
    public void Create_SetsTypeAndIntensity(WorkoutType type, DifficultyLevel difficulty, double expectedMet)
    {
        var workout = resolver.Resolve(type).Create(CreateRequest(type, difficulty, Timed));

        Assert.Equal(type, workout.Type);
        Assert.Equal(expectedMet, workout.MetValue);
    }

    [Fact]
    public void Create_KeepsExerciseOrder()
    {
        var request = CreateRequest(WorkoutType.Strength, DifficultyLevel.Beginner, Repeated, Timed);

        var workout = resolver.Resolve(WorkoutType.Strength).Create(request);

        Assert.Equal([(2, 1), (1, 2)], workout.Exercises.Select(item => (item.ExerciseId, item.Order)));
    }

    [Fact]
    public void Create_RejectsExercisesUnsuitableForType()
    {
        AssertRejected(WorkoutType.Cardio, Repeated);
        AssertRejected(WorkoutType.Strength, Timed);
        AssertRejected(WorkoutType.Yoga, Timed, Repeated);
    }

    [Fact]
    public void Create_RejectsExerciseWithBothVolumes()
    {
        AssertRejected(WorkoutType.Cardio, new WorkoutExerciseRequest(1, 3, 10, 60));
    }

    private void AssertRejected(WorkoutType type, params WorkoutExerciseRequest[] exercises)
    {
        Assert.Throws<BusinessRuleException>(() =>
            resolver.Resolve(type).Create(CreateRequest(type, DifficultyLevel.Beginner, exercises)));
    }

    private static SaveWorkoutRequest CreateRequest(
        WorkoutType type,
        DifficultyLevel difficulty,
        params WorkoutExerciseRequest[] exercises)
    {
        return new SaveWorkoutRequest("Тренування", "Опис", type, difficulty, 30, exercises);
    }
}
