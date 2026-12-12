using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record ProgramWorkoutRequest(
    [Range(1, int.MaxValue)] int WorkoutId,
    [Required] DayOfWeek? DayOfWeek);

public record SaveProgramRequest(
    [Required, StringLength(100, MinimumLength = 3)] string Title,
    [Required] ProgramGoal? Goal,
    [Required] DifficultyLevel? Difficulty,
    [Range(1, 52)] int DurationWeeks,
    [Required, MinLength(1), MaxLength(21)] IReadOnlyList<ProgramWorkoutRequest> Workouts) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Workouts?.Any(item => item is null) == true)
        {
            yield return new ValidationResult("Список тренувань містить порожній елемент.", [nameof(Workouts)]);
        }
    }
}

public record GenerateProgramRequest(
    [Required] ProgramGoal? Goal,
    [Required] DifficultyLevel? Difficulty,
    [Range(1, 6)] int DaysPerWeek,
    [Range(1, 52)] int DurationWeeks);

public record ProgramWorkoutResponse(
    int WorkoutId,
    string Title,
    WorkoutType Type,
    int DurationMinutes,
    DayOfWeek DayOfWeek);

public record ProgramResponse(
    int Id,
    string Title,
    ProgramGoal Goal,
    DifficultyLevel Difficulty,
    int DurationWeeks,
    int WeeklyMinutes,
    DateTime CreatedAt,
    IReadOnlyList<ProgramWorkoutResponse> Workouts);
