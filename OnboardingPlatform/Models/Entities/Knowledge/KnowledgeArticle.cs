using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class KnowledgeArticle
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public KnowledgeCategory Category { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public ContentStatus Status { get; set; } = ContentStatus.Draft;
    public Guid AuthorId { get; set; }
    public Guid LastModifiedById { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Author { get; set; } = null!;
    public User LastModifiedBy { get; set; } = null!;
    public ICollection<TemplateTask> TemplateTasks { get; set; } = new List<TemplateTask>();
    public ICollection<OnboardingTask> OnboardingTasks { get; set; } = new List<OnboardingTask>();
}
