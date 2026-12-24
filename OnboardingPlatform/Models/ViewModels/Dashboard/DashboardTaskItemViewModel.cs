using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.ViewModels.Dashboard;

public class DashboardTaskItemViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public OnboardingStage Stage { get; set; }
    public string StageLabel { get; set; } = string.Empty;
    public OnboardingTaskStatus Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public string StatusCssClass { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public bool IsOverdue { get; set; }
}
