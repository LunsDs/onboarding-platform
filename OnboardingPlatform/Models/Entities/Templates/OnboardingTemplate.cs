using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class OnboardingTemplate
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string TargetPosition { get; set; } = string.Empty;
    public DepartmentType Department { get; set; }
    public ContentStatus Status { get; set; } = ContentStatus.Draft;
    public int DelayAlertDays { get; set; } = 2;
    public Guid CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User CreatedBy { get; set; } = null!;
    public ICollection<TemplateTask> TemplateTasks { get; set; } = new List<TemplateTask>();
    public ICollection<OnboardingProcess> OnboardingProcesses { get; set; } = new List<OnboardingProcess>();
}
