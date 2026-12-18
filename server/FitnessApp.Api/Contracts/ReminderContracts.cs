using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record SaveReminderRequest(
    [Range(1, int.MaxValue)] int? WorkoutId,
    [Required, StringLength(200, MinimumLength = 2)] string Message,
    [Required] DayOfWeek? DayOfWeek,
    [Required] TimeOnly? Time,
    bool IsEnabled = true);

public record ReminderResponse(
    int Id,
    int? WorkoutId,
    string? WorkoutTitle,
    string Message,
    DayOfWeek DayOfWeek,
    TimeOnly Time,
    bool IsEnabled);

public record NotificationResponse(
    int Id,
    NotificationType Type,
    string Title,
    string Message,
    DateTime CreatedAt,
    bool IsRead);

public record NotificationListResponse(int UnreadCount, IReadOnlyList<NotificationResponse> Items);
