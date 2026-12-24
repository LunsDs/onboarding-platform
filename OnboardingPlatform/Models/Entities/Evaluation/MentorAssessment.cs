using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class MentorAssessment
{
    public int Id { get; set; }
    public Guid ProcessId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid MentorId { get; set; }
    public string SkillArea { get; set; } = string.Empty;
    public int Rating { get; set; }
    public ReadinessLevel Readiness { get; set; }
    public string? AreasForImprovement { get; set; }
    public DateTime AssessedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public OnboardingProcess Process { get; set; } = null!;
    public User Employee { get; set; } = null!;
    public User Mentor { get; set; } = null!;
}
