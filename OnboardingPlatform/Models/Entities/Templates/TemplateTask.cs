using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class TemplateTask
{
    public int Id { get; set; }
    public Guid TemplateId { get; set; }
    public Guid? ArticleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public OnboardingStage Stage { get; set; }
    public TaskType TaskType { get; set; } = TaskType.Formal;
    public TaskCategory Category { get; set; } = TaskCategory.Formalities;
    public bool RequiresAttachment { get; set; } = false;
    public int RelativeDueDays { get; set; } = 1;
    public int SortOrder { get; set; } = 0;
    public string? DefaultSubtasks { get; set; }

    // Relacje
    public OnboardingTemplate Template { get; set; } = null!;
    public KnowledgeArticle? Article { get; set; }
}
