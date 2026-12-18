using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Models;

public class User
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string Name { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public Gender? Gender { get; set; }
    public DateOnly? BirthDate { get; set; }
    public double? WeightKg { get; set; }
    public double? HeightCm { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<TrainingProgram> Programs { get; set; } = [];
    public ICollection<WorkoutSession> Sessions { get; set; } = [];
    public ICollection<WeightEntry> WeightEntries { get; set; } = [];
    public ICollection<UserAchievement> Achievements { get; set; } = [];
    public ICollection<ChallengeParticipant> Challenges { get; set; } = [];
    public ICollection<Reminder> Reminders { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
}
