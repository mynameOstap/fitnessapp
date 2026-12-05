using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Models;

public class TrainingProgram
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public required string Title { get; set; }
    public required string Goal { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public int DurationWeeks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<ProgramWorkout> Workouts { get; set; } = [];
}
