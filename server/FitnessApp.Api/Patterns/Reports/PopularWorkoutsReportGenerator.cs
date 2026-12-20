using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;

namespace FitnessApp.Api.Patterns.Reports;

public class PopularWorkoutsReportGenerator(AppDbContext context) : ReportGenerator<PopularWorkoutRow>(context)
{
    private const int TopSize = 10;

    protected override string Title => "Найпопулярніші тренування";

    protected override Task<IReadOnlyList<PopularWorkoutRow>> BuildRowsAsync(
        ReportContext report,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<PopularWorkoutRow> rows = report.Sessions
            .GroupBy(session => session.WorkoutId)
            .Select(group => new
            {
                Workout = group.First(),
                Sessions = group.Count(),
                UniqueUsers = group.Select(session => session.UserId).Distinct().Count(),
                Minutes = group.Sum(session => session.Minutes)
            })
            .OrderByDescending(item => item.Sessions)
            .ThenByDescending(item => item.UniqueUsers)
            .ThenBy(item => item.Workout.WorkoutId)
            .Take(TopSize)
            .Select((item, index) => new PopularWorkoutRow(
                index + 1,
                item.Workout.WorkoutId,
                item.Workout.WorkoutTitle,
                item.Workout.Type,
                item.Sessions,
                item.UniqueUsers,
                Average(item.Minutes, item.Sessions)))
            .ToList();

        return Task.FromResult(rows);
    }

    protected override Task<IReadOnlyList<ReportMetric>> BuildSummaryAsync(
        ReportContext report,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ReportMetric> summary =
        [
            new("Виконано тренувань", report.Sessions.Count),
            new("Різних тренувань", report.Sessions.Select(session => session.WorkoutId).Distinct().Count())
        ];

        return Task.FromResult(summary);
    }
}
