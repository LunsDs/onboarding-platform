using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.NewEmployee;
    public DepartmentType Department { get; set; } = DepartmentType.It;
    public bool CanEditKnowledge { get; set; } = false;
    public string? JobTitle { get; set; }
    public string? AvatarUrl { get; set; }
    public string? TeamsLink { get; set; }
    public AvailabilityStatus Availability { get; set; } = AvailabilityStatus.Available;
    public int MentorPoints { get; set; } = 0;
    public MentorLevel MentorLevel { get; set; } = MentorLevel.JuniorMentor;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<OnboardingTemplate> CreatedTemplates { get; set; } = new List<OnboardingTemplate>();
    public ICollection<OnboardingProcess> OnboardingProcesses { get; set; } = new List<OnboardingProcess>();
    public ICollection<OnboardingProcess> MentoredProcesses { get; set; } = new List<OnboardingProcess>();
    public ICollection<OnboardingProcess> AssignedProcesses { get; set; } = new List<OnboardingProcess>();
    public ICollection<OnboardingTask> AssignedTasks { get; set; } = new List<OnboardingTask>();
    public ICollection<OnboardingTask> VerifiedTasks { get; set; } = new List<OnboardingTask>();
    public ICollection<TaskAttachment> UploadedAttachments { get; set; } = new List<TaskAttachment>();
    public ICollection<TaskComment> TaskComments { get; set; } = new List<TaskComment>();
    public ICollection<OneOnOneMeeting> MentorMeetings { get; set; } = new List<OneOnOneMeeting>();
    public ICollection<OneOnOneMeeting> EmployeeMeetings { get; set; } = new List<OneOnOneMeeting>();
    public ICollection<MentorBadge> MentorBadges { get; set; } = new List<MentorBadge>();
    public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
    public ICollection<KnowledgeArticle> AuthoredArticles { get; set; } = new List<KnowledgeArticle>();
    public ICollection<KnowledgeArticle> ModifiedArticles { get; set; } = new List<KnowledgeArticle>();
    public ICollection<FaqItem> AskedFaqItems { get; set; } = new List<FaqItem>();
    public ICollection<FaqItem> AnsweredFaqItems { get; set; } = new List<FaqItem>();
    public ICollection<FaqItem> ApprovedFaqItems { get; set; } = new List<FaqItem>();
    public ICollection<GlossaryTerm> AuthoredGlossaryTerms { get; set; } = new List<GlossaryTerm>();
    public ICollection<GlossaryTerm> ModifiedGlossaryTerms { get; set; } = new List<GlossaryTerm>();
    public ICollection<Evaluation> CreatedEvaluations { get; set; } = new List<Evaluation>();
    public ICollection<EvaluationAssignment> EvaluationAssignments { get; set; } = new List<EvaluationAssignment>();
    public ICollection<EvaluationAssignment> AssignedEvaluations { get; set; } = new List<EvaluationAssignment>();
    public ICollection<MentorAssessment> ReceivedAssessments { get; set; } = new List<MentorAssessment>();
    public ICollection<MentorAssessment> GivenAssessments { get; set; } = new List<MentorAssessment>();
}
