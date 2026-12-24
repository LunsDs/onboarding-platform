namespace OnboardingPlatform.Models.ViewModels.Dashboard;

public class DashboardViewModel
{
    public string EmployeeFirstName { get; set; } = string.Empty;
    public string CurrentDateFormatted { get; set; } = string.Empty;

    public bool HasActiveProcess { get; set; }
    public string StageHeadline { get; set; } = string.Empty;
    public int CurrentDay { get; set; }
    public int TotalDays { get; set; } = 30;
    public int ProgressPercent { get; set; }
    public int CompletedTasksCount { get; set; }
    public int TotalTasksCount { get; set; }
    public int PendingTasksCount { get; set; }

    public List<StageProgressViewModel> Stages { get; set; } = new();
    public MentorCardViewModel? Mentor { get; set; }
    public List<DashboardTaskItemViewModel> UpcomingTasks { get; set; } = new();
}
