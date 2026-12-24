using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class Evaluation
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public EvaluationType Type { get; set; }
    public int? PassingScorePercent { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User CreatedBy { get; set; } = null!;
    public ICollection<EvaluationQuestion> Questions { get; set; } = new List<EvaluationQuestion>();
    public ICollection<EvaluationAssignment> Assignments { get; set; } = new List<EvaluationAssignment>();
}
