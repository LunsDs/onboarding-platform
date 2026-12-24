using System.Globalization;
using Microsoft.EntityFrameworkCore;
using OnboardingPlatform.Data;
using OnboardingPlatform.Exceptions;
using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;
using OnboardingPlatform.Models.ViewModels.Dashboard;
using OnboardingPlatform.Services.Interfaces;

namespace OnboardingPlatform.Services.Implementations;

public class DashboardService : IDashboardService
{
    private const string DevFallbackEmail = "pracownik@nowywfirmie.pl";

    private readonly AppDbContext _context;
    private readonly IHostEnvironment _environment;

    public DashboardService(AppDbContext context, IHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(Guid? currentUserId)
    {
        var user = await ResolveUserAsync(currentUserId);

        var polishCulture = new CultureInfo("pl-PL");
        var dateText = DateTime.Now.ToString("dddd, d MMMM", polishCulture).ToUpper(polishCulture);

        var model = new DashboardViewModel
        {
            EmployeeFirstName = user.FirstName,
            CurrentDateFormatted = dateText
        };

        var process = await _context.OnboardingProcesses
            .AsNoTracking()
            .Include(p => p.MainMentor)
            .Include(p => p.Tasks)
            .Where(p => p.EmployeeId == user.Id && p.Status != ProcessStatus.Canceled)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();

        if (process is null)
        {
            return model;
        }

        model.HasActiveProcess = true;
        model.Mentor = MapMentorCard(process.MainMentor);

        var elapsedDays = (DateOnly.FromDateTime(DateTime.UtcNow).DayNumber - process.StartDate.DayNumber) + 1;
        model.CurrentDay = Math.Clamp(elapsedDays, 1, model.TotalDays);

        var allTasks = process.Tasks
            .OrderBy(t => t.Stage)
            .ThenBy(t => t.SortOrder)
            .ToList();

        var completedCount = allTasks.Count(t => t.Status == OnboardingTaskStatus.Completed);
        model.TotalTasksCount = allTasks.Count;
        model.CompletedTasksCount = completedCount;
        model.PendingTasksCount = allTasks.Count - completedCount;
        model.ProgressPercent = allTasks.Count == 0
            ? 0
            : (int)Math.Round((double)completedCount / allTasks.Count * 100);

        model.Stages = BuildStageProgress(allTasks);
        model.StageHeadline = BuildStageHeadline(model.ProgressPercent, allTasks);

        var now = DateTime.UtcNow;
        model.UpcomingTasks = allTasks
            .Where(t => t.Status != OnboardingTaskStatus.Completed)
            .OrderBy(t => t.DueDate)
            .ThenBy(t => t.SortOrder)
            .Take(4)
            .Select(t => MapTaskItem(t, now))
            .ToList();

        return model;
    }

    private async Task<User> ResolveUserAsync(Guid? currentUserId)
    {
        User? user = null;

        if (currentUserId.HasValue)
        {
            user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == currentUserId.Value);
        }
        else if (_environment.IsDevelopment())
        {
            // Tymczasowy fallback dla środowiska lokalnego zanim zostanie wdrożone logowanie (Cookie Auth)
            user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == DevFallbackEmail);
        }

        return user ?? throw new AppException(404, "Nie znaleziono konta użytkownika.");
    }

    private static MentorCardViewModel MapMentorCard(User mentor)
    {
        var (label, cssClass) = mentor.Availability switch
        {
            AvailabilityStatus.Available => ("Dostępny", "status-available"),
            AvailabilityStatus.Busy => ("Zajęty", "status-busy"),
            AvailabilityStatus.Away => ("Zaraz wracam", "status-away"),
            _ => ("Niedostępny", "status-offline")
        };

        var initials = $"{mentor.FirstName.FirstOrDefault()}{mentor.LastName.FirstOrDefault()}".ToUpperInvariant();

        return new MentorCardViewModel
        {
            Id = mentor.Id,
            FirstName = mentor.FirstName,
            FullName = $"{mentor.FirstName} {mentor.LastName}",
            Initials = initials,
            JobTitle = string.IsNullOrWhiteSpace(mentor.JobTitle) ? "Mentor wdrożeniowy" : mentor.JobTitle,
            Email = mentor.Email,
            AvatarUrl = mentor.AvatarUrl,
            TeamsLink = mentor.TeamsLink,
            Availability = mentor.Availability,
            AvailabilityLabel = label,
            AvailabilityCssClass = cssClass
        };
    }

    private static List<StageProgressViewModel> BuildStageProgress(List<OnboardingTask> tasks)
    {
        var day1Done = IsStageCompleted(tasks, OnboardingStage.Day1);
        var week1Done = day1Done && IsStageCompleted(tasks, OnboardingStage.Week1);
        var month1Done = week1Done && IsStageCompleted(tasks, OnboardingStage.Month1);
        var allDone = tasks.Count > 0 && tasks.All(t => t.Status == OnboardingTaskStatus.Completed);

        return
        [
            new StageProgressViewModel
            {
                Label = "Dzień 1",
                IsCompleted = day1Done,
                IsCurrent = !day1Done
            },
            new StageProgressViewModel
            {
                Label = "Tydzień 1",
                IsCompleted = week1Done,
                IsCurrent = day1Done && !week1Done
            },
            new StageProgressViewModel
            {
                Label = "Miesiąc 1",
                IsCompleted = month1Done,
                IsCurrent = week1Done && !month1Done
            },
            new StageProgressViewModel
            {
                Label = "Samodzielność",
                IsCompleted = allDone,
                IsCurrent = month1Done && !allDone
            }
        ];
    }

    private static bool IsStageCompleted(List<OnboardingTask> tasks, OnboardingStage stage)
    {
        var stageTasks = tasks.Where(t => t.Stage == stage).ToList();
        return stageTasks.Count > 0 && stageTasks.All(t => t.Status == OnboardingTaskStatus.Completed);
    }

    private static string BuildStageHeadline(int progressPercent, List<OnboardingTask> tasks)
    {
        if (progressPercent >= 100 && tasks.Count > 0)
        {
            return "Wdrożenie ukończone!";
        }

        if (!IsStageCompleted(tasks, OnboardingStage.Day1))
        {
            return "Pierwszy dzień w firmie";
        }

        if (!IsStageCompleted(tasks, OnboardingStage.Week1))
        {
            return "Pierwszy tydzień w toku";
        }

        return "Pierwszy miesiąc – krok do samodzielności";
    }

    private static DashboardTaskItemViewModel MapTaskItem(OnboardingTask task, DateTime now)
    {
        var stageLabel = task.Stage switch
        {
            OnboardingStage.Day1 => "Dzień 1",
            OnboardingStage.Week1 => "Tydzień 1",
            OnboardingStage.Month1 => "Miesiąc 1",
            _ => "Wdrożenie"
        };

        var (statusLabel, statusCss) = task.Status switch
        {
            OnboardingTaskStatus.InProgress => ("W trakcie", "task-badge-progress"),
            OnboardingTaskStatus.PendingVerification => ("Do weryfikacji", "task-badge-pending"),
            OnboardingTaskStatus.Problem => ("Problem", "task-badge-problem"),
            OnboardingTaskStatus.Completed => ("Ukończone", "task-badge-done"),
            _ => ("Do zrobienia", "task-badge-todo")
        };

        return new DashboardTaskItemViewModel
        {
            Id = task.Id,
            Title = task.Title,
            Stage = task.Stage,
            StageLabel = stageLabel,
            Status = task.Status,
            StatusLabel = statusLabel,
            StatusCssClass = statusCss,
            DueDate = task.DueDate,
            IsOverdue = task.Status != OnboardingTaskStatus.Completed && task.DueDate < now
        };
    }
}
