using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Builders;

public class TrainingProgramBuilder : ITrainingProgramBuilder
{
    private readonly List<ProgramWorkout> workouts = [];
    private int userId;
    private string title = string.Empty;
    private ProgramGoal goal = ProgramGoal.GeneralFitness;
    private DifficultyLevel difficulty = DifficultyLevel.Beginner;
    private int durationWeeks = 4;

    public ITrainingProgramBuilder ForUser(int userId)
    {
        this.userId = userId;
        return this;
    }

    public ITrainingProgramBuilder WithTitle(string title)
    {
        this.title = title.Trim();
        return this;
    }

    public ITrainingProgramBuilder WithGoal(ProgramGoal goal)
    {
        this.goal = goal;
        return this;
    }

    public ITrainingProgramBuilder WithDifficulty(DifficultyLevel difficulty)
    {
        this.difficulty = difficulty;
        return this;
    }

    public ITrainingProgramBuilder WithDuration(int weeks)
    {
        durationWeeks = weeks;
        return this;
    }

    public ITrainingProgramBuilder AddWorkout(int workoutId, DayOfWeek dayOfWeek)
    {
        if (workouts.Any(item => item.WorkoutId == workoutId && item.DayOfWeek == dayOfWeek))
        {
            throw new BusinessRuleException("Тренування не може повторюватися в один день.");
        }

        workouts.Add(new ProgramWorkout { WorkoutId = workoutId, DayOfWeek = dayOfWeek });
        return this;
    }

    public TrainingProgram Build()
    {
        if (title.Length == 0)
        {
            throw new BusinessRuleException("Програма повинна мати назву.");
        }

        if (workouts.Count == 0)
        {
            throw new BusinessRuleException("Програма повинна містити хоча б одне тренування.");
        }

        return new TrainingProgram
        {
            UserId = userId,
            Title = title,
            Goal = goal,
            Difficulty = difficulty,
            DurationWeeks = durationWeeks,
            Workouts = [.. workouts]
        };
    }
}
