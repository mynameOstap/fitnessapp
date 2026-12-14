using FitnessApp.Api.Contracts;
using FitnessApp.Api.Models;

namespace FitnessApp.Api.Extensions;

public static class PeriodExtensions
{
    public static IQueryable<WorkoutSession> InPeriod(this IQueryable<WorkoutSession> query, PeriodFilter period)
    {
        if (period.From is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local);
            query = query.Where(session => session.CompletedAt >= start);
        }

        if (period.To is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Local);
            query = query.Where(session => session.CompletedAt < end);
        }

        return query;
    }

    public static IQueryable<WeightEntry> InPeriod(this IQueryable<WeightEntry> query, PeriodFilter period)
    {
        if (period.From is { } from)
        {
            query = query.Where(entry => entry.Date >= from);
        }

        if (period.To is { } to)
        {
            query = query.Where(entry => entry.Date <= to);
        }

        return query;
    }
}
