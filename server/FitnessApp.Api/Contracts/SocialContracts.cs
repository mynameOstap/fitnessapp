using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record AchievementResponse(
    int Id,
    string Title,
    string Description,
    ActivityMetric Metric,
    int Threshold,
    double Progress,
    DateTime? EarnedAt);

public record LeaderboardEntry(int Rank, string Name, double Value, bool IsCurrentUser);

public record LeaderboardResponse(IReadOnlyList<LeaderboardEntry> Top, LeaderboardEntry? CurrentUser);

public record SaveChallengeRequest(
    [Required, StringLength(100, MinimumLength = 3)] string Title,
    [Required, StringLength(1000)] string Description,
    [Required] ActivityMetric? Metric,
    [Range(1, 1000000)] int TargetValue,
    [Required] DateOnly? StartDate,
    [Required] DateOnly? EndDate) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate > EndDate)
        {
            yield return new ValidationResult("Челендж не може закінчитися раніше, ніж почався.", [nameof(EndDate)]);
        }

        if (EndDate == DateOnly.MaxValue)
        {
            yield return new ValidationResult("Некоректна дата завершення.", [nameof(EndDate)]);
        }
    }
}

public record ChallengeResponse(
    int Id,
    string Title,
    string Description,
    ActivityMetric Metric,
    int TargetValue,
    DateOnly StartDate,
    DateOnly EndDate,
    int ParticipantCount,
    bool IsJoined,
    double Progress,
    DateTime? CompletedAt);
