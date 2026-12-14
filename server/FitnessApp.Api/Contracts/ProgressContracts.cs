using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record CreateSessionRequest(
    [Range(1, int.MaxValue)] int WorkoutId,
    [Range(1, 600)] int DurationMinutes,
    [Range(0, 30)] int ExercisesCompleted,
    DateTimeOffset? CompletedAt) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var now = DateTimeOffset.UtcNow;

        if (CompletedAt > now.AddMinutes(5) || CompletedAt < now.AddYears(-1))
        {
            yield return new ValidationResult(
                "Дата тренування має бути в межах останнього року.",
                [nameof(CompletedAt)]);
        }
    }
}

public record SessionResponse(
    int Id,
    int WorkoutId,
    string WorkoutTitle,
    WorkoutType Type,
    DateTime CompletedAt,
    int DurationMinutes,
    int ExercisesCompleted,
    double CaloriesBurned);

public record SaveWeightRequest(
    [Required] DateOnly? Date,
    [Range(20, 400)] double WeightKg) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Date > DateOnly.FromDateTime(DateTime.Today))
        {
            yield return new ValidationResult("Дата зважування не може бути в майбутньому.", [nameof(Date)]);
        }
    }
}

public record WeightResponse(DateOnly Date, double WeightKg);

public record TypeStatisticsResponse(WorkoutType Type, int Workouts, int Minutes, double Calories);

public record StatisticsResponse(
    int TotalWorkouts,
    int TotalMinutes,
    int TotalExercises,
    double TotalCalories,
    double? WeightChangeKg,
    IReadOnlyList<TypeStatisticsResponse> ByType);
