using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Patterns.Reports;

namespace FitnessApp.Tests;

public sealed class ReportGeneratorTests : IDisposable
{
    private static readonly DateOnly Today = DateOnly.FromDateTime(DateTime.Today);

    private readonly TestDatabase database = new();

    [Fact]
    public async Task ProgressReport_ContainsOnlyOwnSessionsForEveryDay()
    {
        var user = database.AddUser();
        database.AddSession(user, minutes: 20, daysAgo: 1);
        database.AddSession(user, minutes: 25, daysAgo: 1);
        database.AddSession(database.AddUser(), minutes: 60, daysAgo: 1);

        var report = await new ProgressReportGenerator(database.Context).GenerateAsync(
            user.Id,
            new PeriodFilter(Today.AddDays(-2), Today),
            CancellationToken.None);

        Assert.Equal([0, 45, 0], report.Rows.Select(row => row.Minutes));
    }

    [Fact]
    public async Task PopularWorkoutsReport_OrdersBySessions()
    {
        var first = database.AddUser();
        var second = database.AddUser();
        database.AddSession(first, 1);
        database.AddSession(first, 5);
        database.AddSession(second, 5);

        var report = await new PopularWorkoutsReportGenerator(database.Context).GenerateAsync(
            first.Id,
            new PeriodFilter(null, null),
            CancellationToken.None);

        Assert.Equal([(5, 2, 2), (1, 1, 1)], report.Rows.Select(row => (row.WorkoutId, row.Sessions, row.UniqueUsers)));
    }

    [Fact]
    public async Task ActivityReport_IgnoresAdmins()
    {
        database.AddSession(database.AddUser(), minutes: 40);
        var admin = database.AddUser("Адмін", UserRole.Admin);
        database.AddSession(admin, minutes: 200);

        var report = await new ActivityReportGenerator(database.Context).GenerateAsync(
            admin.Id,
            new PeriodFilter(Today, Today),
            CancellationToken.None);

        var row = Assert.Single(report.Rows);
        Assert.Equal((1, 1, 40.0), (row.ActiveUsers, row.Workouts, row.AverageMinutes));
    }

    [Fact]
    public async Task Generate_RejectsTooLongPeriod()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            new ProgressReportGenerator(database.Context).GenerateAsync(
                1,
                new PeriodFilter(Today.AddDays(-366), Today),
                CancellationToken.None));
    }

    public void Dispose() => database.Dispose();
}
