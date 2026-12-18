using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Api.Options;

public class ReminderOptions
{
    public const string SectionName = "Reminders";

    [Range(1, 60)]
    public int CheckIntervalSeconds { get; set; } = 30;

    [Range(1, 720)]
    public int MaxDelayMinutes { get; set; } = 60;
}
