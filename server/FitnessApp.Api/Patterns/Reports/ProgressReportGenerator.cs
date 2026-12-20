using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Patterns.Reports;

public class ProgressReportGenerator(AppDbContext context) : ReportGenerator<ProgressReportRow>(context)
{
    protected override string Title => "Графік прогресу користувача";

    protected override IQueryable<WorkoutSession> SelectSessions(IQueryable<WorkoutSession> sessions, int userId)
    {
        return sessions.Where(session => session.UserId == userId);
    }

    protected override async Task<IReadOnlyList<ProgressReportRow>> BuildRowsAsync(
        ReportContext report,
        CancellationToken cancellationToken)
    {
        var weights = await Context.WeightEntries
            .Where(entry => entry.UserId == report.UserId)
            .InPeriod(new PeriodFilter(report.From, report.To))
            .ToDictionaryAsync(entry => entry.Date, entry => entry.WeightKg, cancellationToken);
        var sessionsByDate = report.Sessions.ToLookup(session => session.Date);

        return report.Days
            .Select(date => new ProgressReportRow(
                date,
                sessionsByDate[date].Count(),
                sessionsByDate[date].Sum(session => session.Minutes),
                Math.Round(sessionsByDate[date].Sum(session => session.Calories), 1),
                weights.TryGetValue(date, out var weight) ? weight : null))
            .ToList();
    }

    protected override Task<IReadOnlyList<ReportMetric>> BuildSummaryAsync(
        ReportContext report,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<ReportMetric> summary =
        [
            new("Тренувань", report.Sessions.Count),
            new("Хвилин", report.Sessions.Sum(session => session.Minutes)),
            new("Спалено ккал", Math.Round(report.Sessions.Sum(session => session.Calories), 1)),
            new("Активних днів", report.Sessions.Select(session => session.Date).Distinct().Count())
        ];

        return Task.FromResult(summary);
    }
}
