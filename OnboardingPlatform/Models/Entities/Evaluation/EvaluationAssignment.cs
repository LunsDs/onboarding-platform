using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class EvaluationAssignment
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid EvaluationId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid? ProcessId { get; set; }
    public Guid AssignedById { get; set; }
    public EvaluationStatus Status { get; set; } = EvaluationStatus.Assigned;
    public decimal? ScorePercent { get; set; }
    public string? GeneralComment { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid SubmissionToken { get; set; } = Guid.CreateVersion7();

    // Relacje
    public Evaluation Evaluation { get; set; } = null!;
    public User Employee { get; set; } = null!;
    public OnboardingProcess? Process { get; set; }
    public User AssignedBy { get; set; } = null!;
    public ICollection<EvaluationAnswer> Answers { get; set; } = new List<EvaluationAnswer>();
}
