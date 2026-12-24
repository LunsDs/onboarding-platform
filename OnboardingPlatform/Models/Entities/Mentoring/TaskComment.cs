using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class TaskComment
{
    public int Id { get; set; }
    public Guid TaskId { get; set; }
    public Guid AuthorId { get; set; }
    public CommentType Type { get; set; } = CommentType.General;
    public string Content { get; set; } = string.Empty;
    public bool IsResolved { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public OnboardingTask Task { get; set; } = null!;
    public User Author { get; set; } = null!;
}
