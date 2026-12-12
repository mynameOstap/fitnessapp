using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Builders;

public interface ITrainingProgramBuilder
{
    ITrainingProgramBuilder ForUser(int userId);
    ITrainingProgramBuilder WithTitle(string title);
    ITrainingProgramBuilder WithGoal(ProgramGoal goal);
    ITrainingProgramBuilder WithDifficulty(DifficultyLevel difficulty);
    ITrainingProgramBuilder WithDuration(int weeks);
    ITrainingProgramBuilder AddWorkout(int workoutId, DayOfWeek dayOfWeek);
    TrainingProgram Build();
}
