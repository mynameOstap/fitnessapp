namespace FitnessApp.Api.Models;

public class Exercise
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string MuscleGroup { get; set; }
}
