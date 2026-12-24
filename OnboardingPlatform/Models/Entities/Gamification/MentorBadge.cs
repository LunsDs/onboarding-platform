using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class MentorBadge
{
    public int Id { get; set; }
    public Guid MentorId { get; set; }
    public BadgeType Badge { get; set; }
    public DateTime AwardedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Mentor { get; set; } = null!;
}
