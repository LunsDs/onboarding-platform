using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class OneOnOneMeeting
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid ProcessId { get; set; }
    public Guid MentorId { get; set; }
    public Guid EmployeeId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public MeetingFrequency Frequency { get; set; } = MeetingFrequency.OneTime;
    public MeetingStatus Status { get; set; } = MeetingStatus.Scheduled;
    public bool ReminderSent { get; set; } = false;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacje
    public OnboardingProcess Process { get; set; } = null!;
    public User Mentor { get; set; } = null!;
    public User Employee { get; set; } = null!;
}
