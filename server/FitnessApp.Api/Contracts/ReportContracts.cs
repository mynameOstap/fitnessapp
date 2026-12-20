using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record ReportMetric(string Label, double Value);

public record ReportResponse<TRow>(
    string Title,
    DateOnly From,
    DateOnly To,
    DateTime GeneratedAt,
    IReadOnlyList<ReportMetric> Summary,
    IReadOnlyList<TRow> Rows);

public record ProgressReportRow(
    DateOnly Date,
    int Workouts,
    int Minutes,
    double Calories,
    double? WeightKg);

public record PopularWorkoutRow(
    int Rank,
    int WorkoutId,
    string Title,
    WorkoutType Type,
    int Sessions,
    int UniqueUsers,
    double AverageMinutes);

public record ActivityReportRow(
    DateOnly Date,
    int ActiveUsers,
    int Workouts,
    double AverageMinutes);
