using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data.Seed;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Patterns.Builders;

namespace FitnessApp.Tests;

public class TrainingProgramBuilderTests
{
    private readonly TrainingProgramDirector director = new();

    [Fact]
    public void Build_ReturnsConfiguredProgram()
    {
        var program = new TrainingProgramBuilder()
            .ForUser(7)
            .WithTitle(" Моя програма ")
            .WithGoal(ProgramGoal.MuscleGain)
            .WithDuration(6)
            .AddWorkout(3, DayOfWeek.Monday)
            .Build();

        Assert.Equal(7, program.UserId);
        Assert.Equal("Моя програма", program.Title);
        Assert.Equal(ProgramGoal.MuscleGain, program.Goal);
        Assert.Equal(6, program.DurationWeeks);
        Assert.Single(program.Workouts);
    }

    [Fact]
    public void Build_RequiresTitleAndWorkouts()
    {
        Assert.Throws<BusinessRuleException>(() =>
            new TrainingProgramBuilder().AddWorkout(1, DayOfWeek.Monday).Build());
        Assert.Throws<BusinessRuleException>(() =>
            new TrainingProgramBuilder().WithTitle("Програма").Build());
    }

    [Fact]
    public void AddWorkout_RejectsDuplicateOnSameDay()
    {
        var builder = new TrainingProgramBuilder().AddWorkout(1, DayOfWeek.Monday);

        Assert.Throws<BusinessRuleException>(() => builder.AddWorkout(1, DayOfWeek.Monday));
    }

    [Fact]
    public void BuildPersonal_FollowsGoalAndSpreadsDays()
    {
        var request = new GenerateProgramRequest(ProgramGoal.WeightLoss, DifficultyLevel.Beginner, 3, 8);

        var program = director.BuildPersonal(new TrainingProgramBuilder(), 1, request, SeedData.Workouts);

        Assert.Equal(
            [(1, DayOfWeek.Monday), (3, DayOfWeek.Wednesday), (1, DayOfWeek.Friday)],
            program.Workouts.Select(item => (item.WorkoutId, item.DayOfWeek)));
    }

    [Fact]
    public void BuildPersonal_RequiresSuitableWorkouts()
    {
        var advancedOnly = SeedData.Workouts
            .Where(workout => workout.Difficulty == DifficultyLevel.Advanced)
            .ToList();
        var request = new GenerateProgramRequest(ProgramGoal.WeightLoss, DifficultyLevel.Beginner, 3, 8);

        Assert.Throws<BusinessRuleException>(() =>
            director.BuildPersonal(new TrainingProgramBuilder(), 1, request, advancedOnly));
    }
}
