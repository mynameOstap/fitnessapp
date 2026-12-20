using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Reports;

public record ReportSession(
    int UserId,
    int WorkoutId,
    string WorkoutTitle,
    WorkoutType Type,
    DateTime CompletedAt,
    int Minutes,
    double Calories)
{
    public DateOnly Date => DateOnly.FromDateTime(CompletedAt.ToLocalTime());
}

public record ReportContext(
    int UserId,
    DateOnly From,
    DateOnly To,
    IReadOnlyList<ReportSession> Sessions)
{
    public IEnumerable<DateOnly> Days =>
        Enumerable.Range(0, To.DayNumber - From.DayNumber + 1).Select(offset => From.AddDays(offset));
}
