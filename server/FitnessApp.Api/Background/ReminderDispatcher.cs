using FitnessApp.Api.Data;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FitnessApp.Api.Background;

public class ReminderDispatcher(
    AppDbContext context,
    TimeProvider timeProvider,
    IOptions<ReminderOptions> options)
{
    public async Task<int> DispatchAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetLocalNow().DateTime;
        var today = DateOnly.FromDateTime(now);
        var maxDelay = TimeSpan.FromMinutes(options.Value.MaxDelayMinutes);

        var candidates = await context.Reminders
            .Include(reminder => reminder.Workout)
            .Where(reminder => reminder.IsEnabled
                && reminder.DayOfWeek == now.DayOfWeek
                && (reminder.LastSentOn == null || reminder.LastSentOn != today))
            .ToListAsync(cancellationToken);
        var due = candidates.Where(reminder => IsDue(reminder, now.TimeOfDay, maxDelay)).ToList();

        foreach (var reminder in due)
        {
            reminder.LastSentOn = today;
            context.Notifications.Add(new Notification
            {
                UserId = reminder.UserId,
                Type = NotificationType.Reminder,
                Title = reminder.Workout?.Title ?? "Час тренуватися",
                Message = reminder.Message
            });
        }

        await context.SaveChangesAsync(cancellationToken);

        return due.Count;
    }

    private static bool IsDue(Reminder reminder, TimeSpan now, TimeSpan maxDelay)
    {
        var delay = now - reminder.Time.ToTimeSpan();

        return delay >= TimeSpan.Zero && delay <= maxDelay;
    }
}
