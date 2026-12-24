namespace OnboardingPlatform.Models.Entities;

public class GlossaryTerm
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Term { get; set; } = string.Empty;
    public string? Synonyms { get; set; }
    public string Definition { get; set; } = string.Empty;
    public string? UsageExample { get; set; }
    public Guid AuthorId { get; set; }
    public Guid LastModifiedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Author { get; set; } = null!;
    public User LastModifiedBy { get; set; } = null!;
}
