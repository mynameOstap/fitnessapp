using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Models;

public class Achievement
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public ActivityMetric Metric { get; set; }
    public int Threshold { get; set; }
}
