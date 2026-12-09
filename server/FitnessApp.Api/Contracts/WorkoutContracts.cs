using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record WorkoutFilter(
    WorkoutType? Type,
    DifficultyLevel? Difficulty,
    [Range(1, 300)] int? MaxDuration,
    [StringLength(100)] string? Search);

public record WorkoutExerciseRequest(
    [Range(1, int.MaxValue)] int ExerciseId,
    [Range(1, 20)] int Sets,
    [Range(1, 1000)] int? Repetitions,
    [Range(5, 7200)] int? DurationSeconds);

public record SaveWorkoutRequest(
    [Required, StringLength(100, MinimumLength = 3)] string Title,
    [Required, StringLength(1000)] string Description,
    [Required] WorkoutType? Type,
    [Required] DifficultyLevel? Difficulty,
    [Range(5, 300)] int DurationMinutes,
    [Required, MinLength(1), MaxLength(30)] IReadOnlyList<WorkoutExerciseRequest> Exercises) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Exercises?.Any(item => item is null) == true)
        {
            yield return new ValidationResult("Список вправ містить порожній елемент.", [nameof(Exercises)]);
        }
    }
}

public record WorkoutSummaryResponse(
    int Id,
    string Title,
    string Description,
    WorkoutType Type,
    DifficultyLevel Difficulty,
    int DurationMinutes,
    int ExerciseCount);

public record WorkoutExerciseResponse(
    int ExerciseId,
    string Name,
    string Description,
    string MuscleGroup,
    int Order,
    int Sets,
    int? Repetitions,
    int? DurationSeconds);

public record WorkoutDetailsResponse(
    int Id,
    string Title,
    string Description,
    WorkoutType Type,
    DifficultyLevel Difficulty,
    int DurationMinutes,
    double MetValue,
    IReadOnlyList<WorkoutExerciseResponse> Exercises);
