using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Patterns.Reports;

public abstract class ReportGenerator<TRow>(AppDbContext context)
{
    private const int DefaultPeriodDays = 30;
    private const int MaxPeriodDays = 366;

    protected AppDbContext Context { get; } = context;

    protected abstract string Title { get; }

    public async Task<ReportResponse<TRow>> GenerateAsync(
        int userId,
        PeriodFilter period,
        CancellationToken cancellationToken)
    {
        var (from, to) = ResolvePeriod(period);
        var sessions = await LoadSessionsAsync(userId, from, to, cancellationToken);
        var report = new ReportContext(userId, from, to, sessions);
        var rows = await BuildRowsAsync(report, cancellationToken);
        var summary = await BuildSummaryAsync(report, cancellationToken);

        return new ReportResponse<TRow>(Title, from, to, DateTime.UtcNow, summary, rows);
    }

    protected virtual IQueryable<WorkoutSession> SelectSessions(IQueryable<WorkoutSession> sessions, int userId)
    {
        return sessions;
    }

    protected abstract Task<IReadOnlyList<TRow>> BuildRowsAsync(
        ReportContext report,
        CancellationToken cancellationToken);

    protected abstract Task<IReadOnlyList<ReportMetric>> BuildSummaryAsync(
        ReportContext report,
        CancellationToken cancellationToken);

    protected static double Average(double total, int count)
    {
        return count == 0 ? 0 : Math.Round(total / count, 1);
    }

    private static (DateOnly From, DateOnly To) ResolvePeriod(PeriodFilter period)
    {
        var to = period.To ?? DateOnly.FromDateTime(DateTime.Today);
        var from = period.From ?? DateOnly.FromDayNumber(Math.Max(0, to.DayNumber - DefaultPeriodDays + 1));

        if (from > to)
        {
            throw new BusinessRuleException("Початок періоду не може бути пізніше за кінець.");
        }

        if (to.DayNumber - from.DayNumber >= MaxPeriodDays)
        {
            throw new BusinessRuleException($"Період звіту не може перевищувати {MaxPeriodDays} днів.");
        }

        return (from, to);
    }

    private async Task<IReadOnlyList<ReportSession>> LoadSessionsAsync(
        int userId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken)
    {
        return await SelectSessions(Context.WorkoutSessions, userId)
            .InPeriod(new PeriodFilter(from, to))
            .Select(session => new ReportSession(
                session.UserId,
                session.WorkoutId,
                session.Workout.Title,
                session.Workout.Type,
                session.CompletedAt,
                session.DurationMinutes,
                session.CaloriesBurned))
            .ToListAsync(cancellationToken);
    }
}
