using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal sealed record SeededOnboarding(
    OnboardingProcess ProcessJan,
    OnboardingProcess ProcessAnna,
    OnboardingTask JanTask1,
    OnboardingTask JanTask2,
    OnboardingTask JanTask3,
    OnboardingTask JanTask4,
    OnboardingTask AnnaTask1);

internal static class OnboardingSeeder
{
    public static SeededOnboarding Seed(
        AppDbContext context,
        SeededUsers users,
        SeededKnowledge knowledge,
        SeededTemplates templates,
        DateTime now)
    {
        var processJan = new OnboardingProcess
        {
            Employee = users.EmpJan,
            Template = templates.TemplateIt,
            MainMentor = users.MentorMarek,
            AssignedByHr = users.Hr,
            StartDate = DateOnly.FromDateTime(now.AddDays(-7)),
            Status = ProcessStatus.InProgress,
            CreatedAt = now.AddDays(-7)
        };

        var processAnna = new OnboardingProcess
        {
            Employee = users.EmpAnna,
            Template = templates.TemplateMarketing,
            MainMentor = users.MentorKasia,
            AssignedByHr = users.Hr,
            StartDate = DateOnly.FromDateTime(now.AddDays(-1)),
            Status = ProcessStatus.InProgress,
            CreatedAt = now.AddDays(-1)
        };

        context.OnboardingProcesses.AddRange(processJan, processAnna);

        var janTask1 = new OnboardingTask
        {
            Process = processJan,
            AssignedMentor = users.MentorMarek,
            Article = knowledge.ArticleLeave,
            Title = "Podpisanie dokumentów kadrowych i szkolenie BHP",
            Description = "Ukończ szkolenie wstępne BHP oraz zapoznaj się z regulaminem pracy i zasadami urlopowymi.",
            Stage = OnboardingStage.Day1,
            TaskType = TaskType.Formal,
            Category = TaskCategory.Formalities,
            Status = OnboardingTaskStatus.Completed,
            RequiresAttachment = true,
            DueDate = now.AddDays(-6),
            SortOrder = 1,
            SubmittedAt = now.AddDays(-7).AddHours(4),
            VerifiedBy = users.MentorMarek,
            VerifiedAt = now.AddDays(-7).AddHours(6),
            CompletedAt = now.AddDays(-7).AddHours(6)
        };

        var janTask2 = new OnboardingTask
        {
            Process = processJan,
            AssignedMentor = users.MentorMarek,
            Article = knowledge.ArticleVpn,
            Title = "Odbiór laptopa i konfiguracja VPN",
            Description = "Skonfiguruj stację roboczą, dostęp do poczty firmowej, MS Teams oraz połączenie VPN.",
            Stage = OnboardingStage.Day1,
            TaskType = TaskType.Technical,
            Category = TaskCategory.Equipment,
            Status = OnboardingTaskStatus.Completed,
            RequiresAttachment = false,
            DueDate = now.AddDays(-6),
            SortOrder = 2,
            SubmittedAt = now.AddDays(-6).AddHours(2),
            VerifiedBy = users.MentorMarek,
            VerifiedAt = now.AddDays(-6).AddHours(3),
            CompletedAt = now.AddDays(-6).AddHours(3)
        };

        var janTask3 = new OnboardingTask
        {
            Process = processJan,
            AssignedMentor = users.MentorMarek,
            Article = knowledge.ArticleGit,
            Title = "Uruchomienie środowiska lokalnego (.NET 10 + LocalDB)",
            Description = "Sklonuj repozytorium zespołu, uruchom migracje EF Core i zweryfikuj start aplikacji lokalnie.",
            Stage = OnboardingStage.Week1,
            TaskType = TaskType.Technical,
            Category = TaskCategory.Equipment,
            Status = OnboardingTaskStatus.PendingVerification,
            RequiresAttachment = true,
            DueDate = now.AddDays(-1),
            SortOrder = 1,
            SubmittedAt = now.AddHours(-5)
        };

        var janTask4 = new OnboardingTask
        {
            Process = processJan,
            AssignedMentor = users.MentorMarek,
            Article = knowledge.ArticleGit,
            Title = "Pierwszy Pull Request (zadanie rozgrzewkowe)",
            Description = "Rozwiąż drobne zadanie z backlogu i wystaw swój pierwszy Pull Request zgodnie ze standardem zespołu.",
            Stage = OnboardingStage.Week1,
            TaskType = TaskType.Technical,
            Category = TaskCategory.Competency,
            Status = OnboardingTaskStatus.Problem,
            RequiresAttachment = true,
            DueDate = now.AddDays(1),
            SortOrder = 2,
            ProblemReportedAt = now.AddHours(-3)
        };

        var janTask5 = new OnboardingTask
        {
            Process = processJan,
            AssignedMentor = users.MentorMarek,
            Title = "Przegląd architektury i samodzielne wdrożenie funkcjonalności",
            Description = "Zaimplementuj pełny wycinek funkcjonalny (kontroler, serwis, widok) i zaprezentuj go na Demo.",
            Stage = OnboardingStage.Month1,
            TaskType = TaskType.Technical,
            Category = TaskCategory.Competency,
            Status = OnboardingTaskStatus.Todo,
            RequiresAttachment = false,
            DueDate = now.AddDays(21),
            SortOrder = 1
        };

        var annaTask1 = new OnboardingTask
        {
            Process = processAnna,
            AssignedMentor = users.MentorKasia,
            Article = knowledge.ArticleLeave,
            Title = "Formalności startowe i szkolenie BHP",
            Description = "Zapoznaj się z polityką firmy, odbierz sprzęt i ukończ szkolenie BHP.",
            Stage = OnboardingStage.Day1,
            TaskType = TaskType.Formal,
            Category = TaskCategory.Formalities,
            Status = OnboardingTaskStatus.InProgress,
            RequiresAttachment = true,
            DueDate = now.AddDays(1),
            SortOrder = 1
        };

        var annaTask2 = new OnboardingTask
        {
            Process = processAnna,
            AssignedMentor = users.MentorKasia,
            Title = "Zapoznanie z księgą znaku i narzędziami analitycznymi",
            Description = "Przejrzyj Brand Book oraz uzyskaj dostęp do panelu kampanii i kalendarza publikacji.",
            Stage = OnboardingStage.Week1,
            TaskType = TaskType.Formal,
            Category = TaskCategory.Training,
            Status = OnboardingTaskStatus.Todo,
            RequiresAttachment = false,
            DueDate = now.AddDays(5),
            SortOrder = 1
        };

        context.OnboardingTasks.AddRange(janTask1, janTask2, janTask3, janTask4, janTask5, annaTask1, annaTask2);

        context.OnboardingSubtasks.AddRange(
            new OnboardingSubtask { Task = janTask1, Title = "Odbierz kartę dostępu", IsCompleted = true, SortOrder = 1 },
            new OnboardingSubtask { Task = janTask1, Title = "Ukończ szkolenie BHP", IsCompleted = true, SortOrder = 2 },
            new OnboardingSubtask { Task = janTask3, Title = "Zainstaluj Visual Studio i .NET 10 SDK", IsCompleted = true, SortOrder = 1 },
            new OnboardingSubtask { Task = janTask3, Title = "Sklonuj repozytorium z GitHub", IsCompleted = true, SortOrder = 2 },
            new OnboardingSubtask { Task = janTask3, Title = "Uruchom Update-Database", IsCompleted = true, SortOrder = 3 },
            new OnboardingSubtask { Task = annaTask1, Title = "Odbierz kartę dostępu w recepcji", IsCompleted = true, SortOrder = 1 },
            new OnboardingSubtask { Task = annaTask1, Title = "Wgraj skan zaświadczenia BHP", IsCompleted = false, SortOrder = 2 });

        context.TaskAttachments.AddRange(
            new TaskAttachment
            {
                Task = janTask1,
                UploadedBy = users.EmpJan,
                Type = AttachmentType.File,
                FileName = "zaswiadczenie_bhp_jan_kowalski.pdf",
                PathOrUrl = "/uploads/tasks/zaswiadczenie_bhp_jan_kowalski.pdf",
                UploadedAt = now.AddDays(-7).AddHours(4)
            },
            new TaskAttachment
            {
                Task = janTask3,
                UploadedBy = users.EmpJan,
                Type = AttachmentType.Link,
                FileName = "Zrzut uruchomionej aplikacji lokalnej",
                PathOrUrl = "https://github.com/nowywfirmie/onboarding-platform/pull/1",
                UploadedAt = now.AddHours(-5)
            },
            new TaskAttachment
            {
                Task = janTask4,
                UploadedBy = users.MentorMarek,
                Type = AttachmentType.HelperMaterial,
                FileName = "Checklista Code Review.pdf",
                PathOrUrl = "/resources/checklista_code_review.pdf",
                UploadedAt = now.AddDays(-3)
            });

        return new SeededOnboarding(processJan, processAnna, janTask1, janTask2, janTask3, janTask4, annaTask1);
    }
}
