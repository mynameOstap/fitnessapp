namespace FitnessApp.Api.Models;

public class ChallengeParticipant
{
    public int ChallengeId { get; set; }
    public Challenge Challenge { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public double Progress { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
}
