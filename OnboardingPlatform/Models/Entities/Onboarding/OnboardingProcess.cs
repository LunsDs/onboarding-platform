using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class OnboardingProcess
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid EmployeeId { get; set; }
    public Guid TemplateId { get; set; }
    public Guid MainMentorId { get; set; }
    public Guid AssignedByHrId { get; set; }
    public DateOnly StartDate { get; set; }
    public ProcessStatus Status { get; set; } = ProcessStatus.InProgress;
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Employee { get; set; } = null!;
    public OnboardingTemplate Template { get; set; } = null!;
    public User MainMentor { get; set; } = null!;
    public User AssignedByHr { get; set; } = null!;
    public ICollection<OnboardingTask> Tasks { get; set; } = new List<OnboardingTask>();
    public ICollection<OneOnOneMeeting> Meetings { get; set; } = new List<OneOnOneMeeting>();
    public ICollection<EvaluationAssignment> EvaluationAssignments { get; set; } = new List<EvaluationAssignment>();
    public ICollection<MentorAssessment> MentorAssessments { get; set; } = new List<MentorAssessment>();
}
