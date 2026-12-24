using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal static class CoreSeeder
{
    public static void Seed(
        AppDbContext context,
        SeededUsers users,
        SeededKnowledge knowledge,
        SeededTemplates templates,
        SeededOnboarding onboarding,
        SeededMeetings meetings,
        SeededEvaluations evaluations,
        DateTime now)
    {
        context.Notifications.AddRange(
            new Notification
            {
                Recipient = users.MentorMarek,
                Type = NotificationType.TaskVerification,
                Title = "Zadanie czeka na weryfikację",
                Message = "Jan Kowalski oznaczył zadanie „Uruchomienie środowiska lokalnego” jako gotowe do sprawdzenia.",
                RelatedEntityType = AuditEntityType.OnboardingTask,
                RelatedEntityId = onboarding.JanTask3.Id,
                IsRead = false,
                EmailSent = true,
                CreatedAt = now.AddHours(-5)
            },
            new Notification
            {
                Recipient = users.MentorMarek,
                Type = NotificationType.ProblemReported,
                Title = "Zgłoszono problem w zadaniu",
                Message = "Jan Kowalski zgłosił problem z uprawnieniami GitHub w zadaniu „Pierwszy Pull Request”.",
                RelatedEntityType = AuditEntityType.OnboardingTask,
                RelatedEntityId = onboarding.JanTask4.Id,
                IsRead = false,
                EmailSent = true,
                CreatedAt = now.AddHours(-3)
            },
            new Notification
            {
                Recipient = users.EmpJan,
                Type = NotificationType.EvaluationAssigned,
                Title = "Nowa ankieta do wypełnienia",
                Message = "Dział HR przypisał Ci ankietę satysfakcji po pierwszym tygodniu wdrożenia.",
                RelatedEntityType = AuditEntityType.Evaluation,
                RelatedEntityId = evaluations.EvalSurvey.Id,
                IsRead = false,
                EmailSent = false,
                CreatedAt = now.AddDays(-1)
            },
            new Notification
            {
                Recipient = users.EmpJan,
                Type = NotificationType.MeetingReminder,
                Title = "Nadchodzące spotkanie 1-on-1",
                Message = "Przypomnienie o zaplanowanym spotkaniu 1-on-1 z Markiem Zielińskim.",
                RelatedEntityType = AuditEntityType.OneOnOneMeeting,
                RelatedEntityId = meetings.MeetingUpcomingJan.Id,
                IsRead = true,
                EmailSent = true,
                CreatedAt = now.AddDays(-1)
            },
            new Notification
            {
                Recipient = users.MentorMarek,
                Type = NotificationType.BadgeEarned,
                Title = "Zdobyto nową odznakę!",
                Message = "Gratulacje! Otrzymałeś odznakę „Mistrz Wdrożeń”.",
                IsRead = true,
                EmailSent = false,
                CreatedAt = now.AddDays(-5)
            });

        context.AuditLogs.AddRange(
            new AuditLog
            {
                EntityType = AuditEntityType.OnboardingTemplate,
                EntityId = templates.TemplateIt.Id,
                Action = AuditActionType.Published,
                Actor = users.Hr,
                Details = "Opublikowano szablon Onboarding Junior .NET Developer.",
                CreatedAt = now.AddDays(-10)
            },
            new AuditLog
            {
                EntityType = AuditEntityType.OnboardingProcess,
                EntityId = onboarding.ProcessJan.Id,
                Action = AuditActionType.Created,
                Actor = users.Hr,
                Details = "Przypisano ścieżkę wdrożenia pracownikowi Jan Kowalski (mentor: Marek Zieliński).",
                CreatedAt = now.AddDays(-7)
            },
            new AuditLog
            {
                EntityType = AuditEntityType.OnboardingTask,
                EntityId = onboarding.JanTask1.Id,
                Action = AuditActionType.Verified,
                Actor = users.MentorMarek,
                Details = "Zaakceptowano wykonanie zadania i potwierdzenie BHP.",
                CreatedAt = now.AddDays(-7).AddHours(6)
            },
            new AuditLog
            {
                EntityType = AuditEntityType.KnowledgeArticle,
                EntityId = knowledge.ArticleGit.Id,
                Action = AuditActionType.Updated,
                Actor = users.Leader,
                Details = "Zaktualizowano sekcję dotyczącą rebase przed Pull Requestem.",
                CreatedAt = now.AddDays(-10)
            });
    }
}
