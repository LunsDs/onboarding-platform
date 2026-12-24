namespace OnboardingPlatform.Models.Entities;

public class OnboardingSubtask
{
    public int Id { get; set; }
    public Guid TaskId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
    public int SortOrder { get; set; } = 0;

    // Relacje
    public OnboardingTask Task { get; set; } = null!;
}
