namespace FitnessApp.Api.Models;

public class WeightEntry
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateOnly Date { get; set; }
    public double WeightKg { get; set; }
}
