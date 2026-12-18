using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class ReminderService(AppDbContext context, TimeProvider timeProvider) : IReminderService
{
    public async Task<IReadOnlyList<ReminderResponse>> GetAllAsync(int userId, CancellationToken cancellationToken)
    {
        var reminders = await context.Reminders
            .AsNoTracking()
            .Include(reminder => reminder.Workout)
            .Where(reminder => reminder.UserId == userId)
            .ToListAsync(cancellationToken);

        return reminders
            .OrderBy(reminder => ((int)reminder.DayOfWeek + 6) % 7)
            .ThenBy(reminder => reminder.Time)
            .Select(ToResponse)
            .ToList();
    }

    public async Task<ReminderResponse> CreateAsync(
        int userId,
        SaveReminderRequest request,
        CancellationToken cancellationToken)
    {
        var reminder = new Reminder { UserId = userId, Message = string.Empty };
        await ApplyAsync(reminder, request, cancellationToken);

        context.Reminders.Add(reminder);
        await context.SaveChangesAsync(cancellationToken);

        return ToResponse(reminder);
    }

    public async Task<ReminderResponse> UpdateAsync(
        int userId,
        int id,
        SaveReminderRequest request,
        CancellationToken cancellationToken)
    {
        var reminder = await FindAsync(userId, id, cancellationToken);
        await ApplyAsync(reminder, request, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return ToResponse(reminder);
    }

    public async Task DeleteAsync(int userId, int id, CancellationToken cancellationToken)
    {
        context.Reminders.Remove(await FindAsync(userId, id, cancellationToken));
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<Reminder> FindAsync(int userId, int id, CancellationToken cancellationToken)
    {
        return await context.Reminders
            .SingleOrDefaultAsync(reminder => reminder.Id == id && reminder.UserId == userId, cancellationToken)
            ?? throw new NotFoundException("Нагадування не знайдено.");
    }

    private async Task ApplyAsync(
        Reminder reminder,
        SaveReminderRequest request,
        CancellationToken cancellationToken)
    {
        Workout? workout = null;

        if (request.WorkoutId is { } workoutId)
        {
            workout = await context.Workouts
                .SingleOrDefaultAsync(item => item.Id == workoutId, cancellationToken)
                ?? throw new BusinessRuleException("Тренування не знайдено.");
        }

        var requestedTime = request.Time!.Value;
        var time = new TimeOnly(requestedTime.Hour, requestedTime.Minute);
        var now = timeProvider.GetLocalNow().DateTime;

        reminder.WorkoutId = workout?.Id;
        reminder.Workout = workout;
        reminder.Message = request.Message.Trim();
        reminder.DayOfWeek = request.DayOfWeek!.Value;
        reminder.Time = time;
        reminder.IsEnabled = request.IsEnabled;
        reminder.LastSentOn = time <= TimeOnly.FromDateTime(now) ? DateOnly.FromDateTime(now) : null;
    }

    private static ReminderResponse ToResponse(Reminder reminder)
    {
        return new ReminderResponse(
            reminder.Id,
            reminder.WorkoutId,
            reminder.Workout?.Title,
            reminder.Message,
            reminder.DayOfWeek,
            reminder.Time,
            reminder.IsEnabled);
    }
}
