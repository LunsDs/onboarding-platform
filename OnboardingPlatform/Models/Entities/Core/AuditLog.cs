using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class AuditLog
{
    public int Id { get; set; }
    public AuditEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public AuditActionType Action { get; set; }
    public Guid ActorId { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public User Actor { get; set; } = null!;
}
