using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class OnboardingTask
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ProcessId { get; set; }
    public Guid? AssignedMentorId { get; set; }
    public Guid? ArticleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public OnboardingStage Stage { get; set; }
    public TaskType TaskType { get; set; }
    public TaskCategory Category { get; set; }
    public OnboardingTaskStatus Status { get; set; } = OnboardingTaskStatus.Todo;
    public bool RequiresAttachment { get; set; } = false;
    public DateTime DueDate { get; set; }
    public int SortOrder { get; set; } = 0;
    public DateTime? SubmittedAt { get; set; }
    public DateTime? ProblemReportedAt { get; set; }
    public Guid? VerifiedById { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    // Relacje
    public OnboardingProcess Process { get; set; } = null!;
    public User? AssignedMentor { get; set; }
    public KnowledgeArticle? Article { get; set; }
    public User? VerifiedBy { get; set; }
    public ICollection<OnboardingSubtask> Subtasks { get; set; } = new List<OnboardingSubtask>();
    public ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
