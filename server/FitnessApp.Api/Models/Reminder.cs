namespace FitnessApp.Api.Models;

public class Reminder
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public int? WorkoutId { get; set; }
    public Workout? Workout { get; set; }
    public required string Message { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly Time { get; set; }
    public bool IsEnabled { get; set; } = true;
    public DateOnly? LastSentOn { get; set; }
}
