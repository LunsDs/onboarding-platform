namespace OnboardingPlatform.Models.ViewModels.Dashboard;

public class StageProgressViewModel
{
    public string Label { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public bool IsCurrent { get; set; }
}
