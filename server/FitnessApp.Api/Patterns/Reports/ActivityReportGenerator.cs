using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Patterns.Reports;

public class ActivityReportGenerator(AppDbContext context) : ReportGenerator<ActivityReportRow>(context)
{
    protected override string Title => "Середня активність користувачів";

    protected override IQueryable<WorkoutSession> SelectSessions(IQueryable<WorkoutSession> sessions, int userId)
    {
        return sessions.Where(session => session.User.Role == UserRole.User);
    }

    protected override Task<IReadOnlyList<ActivityReportRow>> BuildRowsAsync(
        ReportContext report,
        CancellationToken cancellationToken)
    {
        var sessionsByDate = report.Sessions.ToLookup(session => session.Date);
        IReadOnlyList<ActivityReportRow> rows = report.Days
            .Select(date => BuildRow(date, sessionsByDate[date].ToList()))
            .ToList();

        return Task.FromResult(rows);
    }

    protected override async Task<IReadOnlyList<ReportMetric>> BuildSummaryAsync(
        ReportContext report,
        CancellationToken cancellationToken)
    {
        var registeredUsers = await Context.Users
            .CountAsync(user => user.Role == UserRole.User, cancellationToken);
        var activeUsers = CountUsers(report.Sessions);

        return
        [
            new("Зареєстровано користувачів", registeredUsers),
            new("Активних користувачів", activeUsers),
            new("Тренувань на активного користувача", Average(report.Sessions.Count, activeUsers)),
            new("Хвилин на активного користувача", Average(report.Sessions.Sum(session => session.Minutes), activeUsers)),
            new("Ккал на активного користувача", Average(report.Sessions.Sum(session => session.Calories), activeUsers))
        ];
    }

    private static ActivityReportRow BuildRow(DateOnly date, List<ReportSession> sessions)
    {
        var activeUsers = CountUsers(sessions);

        return new ActivityReportRow(
            date,
            activeUsers,
            sessions.Count,
            Average(sessions.Sum(session => session.Minutes), activeUsers));
    }

    private static int CountUsers(IEnumerable<ReportSession> sessions)
    {
        return sessions.Select(session => session.UserId).Distinct().Count();
    }
}
