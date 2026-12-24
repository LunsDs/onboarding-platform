using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class TaskAttachment
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid TaskId { get; set; }
    public Guid UploadedById { get; set; }
    public AttachmentType Type { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string PathOrUrl { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public OnboardingTask Task { get; set; } = null!;
    public User UploadedBy { get; set; } = null!;
}
