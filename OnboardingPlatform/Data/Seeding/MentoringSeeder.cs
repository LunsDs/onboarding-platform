using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal sealed record SeededMeetings(
    OneOnOneMeeting MeetingPast,
    OneOnOneMeeting MeetingUpcomingJan,
    OneOnOneMeeting MeetingUpcomingAnna);

internal static class MentoringSeeder
{
    public static SeededMeetings Seed(
        AppDbContext context,
        SeededUsers users,
        SeededOnboarding onboarding,
        DateTime now)
    {
        context.TaskComments.AddRange(
            new TaskComment
            {
                Task = onboarding.JanTask3,
                Author = users.MentorMarek,
                Type = CommentType.RejectionReason,
                Content = "Brakowało zrzutu ekranu z potwierdzeniem wykonania migracji — proszę uzupełnić.",
                IsResolved = true,
                CreatedAt = now.AddDays(-1)
            },
            new TaskComment
            {
                Task = onboarding.JanTask4,
                Author = users.EmpJan,
                Type = CommentType.ProblemReport,
                Content = "Nie mam uprawnień do wypchnięcia brancha feature/hello-world do repozytorium GitHub (błąd 403).",
                IsResolved = false,
                CreatedAt = now.AddHours(-3)
            },
            new TaskComment
            {
                Task = onboarding.JanTask4,
                Author = users.MentorMarek,
                Type = CommentType.ProblemReply,
                Content = "Sprawdzam uprawnienia w organizacji GitHub, dam znać za chwilę i nadam dostęp Write.",
                IsResolved = false,
                CreatedAt = now.AddHours(-2)
            },
            new TaskComment
            {
                Task = onboarding.JanTask2,
                Author = users.MentorMarek,
                Type = CommentType.General,
                Content = "Super sprawna konfiguracja środowiska!",
                IsResolved = false,
                CreatedAt = now.AddDays(-6).AddHours(3)
            });

        var meetingPast = new OneOnOneMeeting
        {
            Process = onboarding.ProcessJan,
            Mentor = users.MentorMarek,
            Employee = users.EmpJan,
            ScheduledAt = now.AddDays(-4),
            Frequency = MeetingFrequency.Weekly,
            Status = MeetingStatus.Completed,
            ReminderSent = true,
            Notes = "Omówiliśmy architekturę aplikacji, zasady pracy z Gitem oraz plan na pierwszy tydzień.",
            CreatedAt = now.AddDays(-7)
        };

        var meetingUpcomingJan = new OneOnOneMeeting
        {
            Process = onboarding.ProcessJan,
            Mentor = users.MentorMarek,
            Employee = users.EmpJan,
            ScheduledAt = now.AddDays(2),
            Frequency = MeetingFrequency.Weekly,
            Status = MeetingStatus.Scheduled,
            ReminderSent = false,
            CreatedAt = now.AddDays(-3)
        };

        var meetingUpcomingAnna = new OneOnOneMeeting
        {
            Process = onboarding.ProcessAnna,
            Mentor = users.MentorKasia,
            Employee = users.EmpAnna,
            ScheduledAt = now.AddDays(1),
            Frequency = MeetingFrequency.OneTime,
            Status = MeetingStatus.Scheduled,
            ReminderSent = false,
            CreatedAt = now.AddDays(-1)
        };

        context.OneOnOneMeetings.AddRange(meetingPast, meetingUpcomingJan, meetingUpcomingAnna);

        return new SeededMeetings(meetingPast, meetingUpcomingJan, meetingUpcomingAnna);
    }
}
