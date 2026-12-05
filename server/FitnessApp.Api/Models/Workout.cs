using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Models;

public class Workout
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public WorkoutType Type { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public int DurationMinutes { get; set; }
    public double MetValue { get; set; }
    public ICollection<WorkoutExercise> Exercises { get; set; } = [];
}
