using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class PointTransaction
{
    public int Id { get; set; }
    public Guid MentorId { get; set; }
    public GamificationActivityType ActivityType { get; set; }
    public int Points { get; set; }
    public string ReferenceEntityId { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Mentor { get; set; } = null!;
}
