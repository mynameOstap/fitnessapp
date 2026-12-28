using FitnessApp.Api.Background;
using FitnessApp.Api.Models;
using FitnessApp.Api.Options;
using Microsoft.Extensions.Options;

namespace FitnessApp.Tests;

public sealed class ReminderDispatcherTests : IDisposable
{
    private readonly TestDatabase database = new();
    private readonly FixedTimeProvider time = new(new DateTimeOffset(2026, 12, 28, 18, 0, 0, TimeSpan.Zero));
    private readonly ReminderDispatcher dispatcher;

    public ReminderDispatcherTests()
    {
        dispatcher = new ReminderDispatcher(
            database.Context,
            time,
            Options.Create(new ReminderOptions()));
    }

    [Fact]
    public async Task Dispatch_SendsDueReminderOncePerWeek()
    {
        AddReminder(DayOfWeek.Monday, 18);

        Assert.Equal(1, await DispatchAsync());
        Assert.Equal(0, await DispatchAsync());

        time.Now = time.Now.AddDays(7);
        Assert.Equal(1, await DispatchAsync());
    }

    [Theory]
    [InlineData(DayOfWeek.Tuesday, 18, true)]
    [InlineData(DayOfWeek.Monday, 19, true)]
    [InlineData(DayOfWeek.Monday, 16, true)]
    [InlineData(DayOfWeek.Monday, 18, false)]
    public async Task Dispatch_SkipsReminderThatIsNotDue(DayOfWeek day, int hour, bool isEnabled)
    {
        AddReminder(day, hour, isEnabled);

        Assert.Equal(0, await DispatchAsync());
    }

    public void Dispose() => database.Dispose();

    private void AddReminder(DayOfWeek day, int hour, bool isEnabled = true)
    {
        database.Context.Reminders.Add(new Reminder
        {
            UserId = database.AddUser().Id,
            Message = "Час на тренування",
            DayOfWeek = day,
            Time = new TimeOnly(hour, 0),
            IsEnabled = isEnabled
        });
        database.Context.SaveChanges();
    }

    private Task<int> DispatchAsync() => dispatcher.DispatchAsync(CancellationToken.None);

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = now;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow() => Now;
    }
}
