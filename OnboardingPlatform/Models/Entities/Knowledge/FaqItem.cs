using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class FaqItem
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public KnowledgeCategory Category { get; set; }
    public string Question { get; set; } = string.Empty;
    public string? Answer { get; set; }
    public FaqStatus Status { get; set; } = FaqStatus.Pending;
    public int SortOrder { get; set; } = 0;
    public Guid? AskedById { get; set; }
    public Guid? AnsweredById { get; set; }
    public Guid? ApprovedByHrId { get; set; }
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User? AskedBy { get; set; }
    public User? AnsweredBy { get; set; }
    public User? ApprovedByHr { get; set; }
}
