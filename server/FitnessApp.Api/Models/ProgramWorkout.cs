namespace FitnessApp.Api.Models;

public class ProgramWorkout
{
    public int Id { get; set; }
    public int TrainingProgramId { get; set; }
    public TrainingProgram TrainingProgram { get; set; } = null!;
    public int WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;
    public DayOfWeek DayOfWeek { get; set; }
}
