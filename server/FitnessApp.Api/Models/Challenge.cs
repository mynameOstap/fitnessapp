using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Models;

public class Challenge
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public ActivityMetric Metric { get; set; }
    public int TargetValue { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public ICollection<ChallengeParticipant> Participants { get; set; } = [];
}
