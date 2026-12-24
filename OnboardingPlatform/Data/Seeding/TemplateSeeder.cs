using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal sealed record SeededTemplates(
    OnboardingTemplate TemplateIt,
    OnboardingTemplate TemplateMarketing);

internal static class TemplateSeeder
{
    public static SeededTemplates Seed(AppDbContext context, SeededUsers users, SeededKnowledge knowledge, DateTime now)
    {
        var templateIt = new OnboardingTemplate
        {
            Title = "Onboarding Junior .NET Developer",
            Description = "Kompletna ścieżka wdrożenia technicznego i formalnego dla nowych programistów C# / ASP.NET Core.",
            TargetPosition = "Junior .NET Developer",
            Department = DepartmentType.It,
            Status = ContentStatus.Published,
            DelayAlertDays = 2,
            CreatedBy = users.Hr,
            CreatedAt = now.AddDays(-30),
            UpdatedAt = now.AddDays(-10)
        };

        var templateMarketing = new OnboardingTemplate
        {
            Title = "Onboarding Marketing Specialist",
            Description = "Ścieżka wdrożenia do zespołu marketingu, narzędzi kampanijnych oraz zasad komunikacji marki.",
            TargetPosition = "Marketing Specialist",
            Department = DepartmentType.Marketing,
            Status = ContentStatus.Published,
            DelayAlertDays = 3,
            CreatedBy = users.Hr,
            CreatedAt = now.AddDays(-20),
            UpdatedAt = now.AddDays(-5)
        };

        context.OnboardingTemplates.AddRange(templateIt, templateMarketing);

        context.TemplateTasks.AddRange(
            new TemplateTask
            {
                Template = templateIt,
                Article = knowledge.ArticleLeave,
                Title = "Podpisanie dokumentów kadrowych i szkolenie BHP",
                Description = "Ukończ szkolenie wstępne BHP oraz zapoznaj się z regulaminem pracy i zasadami urlopowymi.",
                Stage = OnboardingStage.Day1,
                TaskType = TaskType.Formal,
                Category = TaskCategory.Formalities,
                RequiresAttachment = true,
                RelativeDueDays = 1,
                SortOrder = 1,
                DefaultSubtasks = "Odbierz kartę dostępu\nUkończ szkolenie BHP\nWgraj skan potwierdzenia"
            },
            new TemplateTask
            {
                Template = templateIt,
                Article = knowledge.ArticleVpn,
                Title = "Odbiór laptopa i konfiguracja VPN",
                Description = "Skonfiguruj stację roboczą, dostęp do poczty firmowej, MS Teams oraz połączenie VPN.",
                Stage = OnboardingStage.Day1,
                TaskType = TaskType.Technical,
                Category = TaskCategory.Equipment,
                RequiresAttachment = false,
                RelativeDueDays = 1,
                SortOrder = 2,
                DefaultSubtasks = "Zaloguj się do poczty i Teams\nZainstaluj klienta VPN\nPrzetestuj połączenie z siecią firmową"
            },
            new TemplateTask
            {
                Template = templateIt,
                Article = knowledge.ArticleGit,
                Title = "Uruchomienie środowiska lokalnego (.NET 10 + LocalDB)",
                Description = "Sklonuj repozytorium zespołu, uruchom migracje EF Core i zweryfikuj start aplikacji lokalnie.",
                Stage = OnboardingStage.Week1,
                TaskType = TaskType.Technical,
                Category = TaskCategory.Equipment,
                RequiresAttachment = true,
                RelativeDueDays = 4,
                SortOrder = 1,
                DefaultSubtasks = "Zainstaluj Visual Studio i .NET 10 SDK\nSklonuj repozytorium z GitHub\nUruchom Update-Database"
            },
            new TemplateTask
            {
                Template = templateIt,
                Article = knowledge.ArticleGit,
                Title = "Pierwszy Pull Request (zadanie rozgrzewkowe)",
                Description = "Rozwiąż drobne zadanie z backlogu i wystaw swój pierwszy Pull Request zgodnie ze standardem zespołu.",
                Stage = OnboardingStage.Week1,
                TaskType = TaskType.Technical,
                Category = TaskCategory.Competency,
                RequiresAttachment = true,
                RelativeDueDays = 7,
                SortOrder = 2
            },
            new TemplateTask
            {
                Template = templateIt,
                Title = "Przegląd architektury i samodzielne wdrożenie funkcjonalności",
                Description = "Zaimplementuj pełny wycinek funkcjonalny (kontroler, serwis, widok) i zaprezentuj go na Demo.",
                Stage = OnboardingStage.Month1,
                TaskType = TaskType.Technical,
                Category = TaskCategory.Competency,
                RequiresAttachment = false,
                RelativeDueDays = 28,
                SortOrder = 1
            },
            new TemplateTask
            {
                Template = templateMarketing,
                Article = knowledge.ArticleLeave,
                Title = "Formalności startowe i szkolenie BHP",
                Description = "Zapoznaj się z polityką firmy, odbierz sprzęt i ukończ szkolenie BHP.",
                Stage = OnboardingStage.Day1,
                TaskType = TaskType.Formal,
                Category = TaskCategory.Formalities,
                RequiresAttachment = true,
                RelativeDueDays = 1,
                SortOrder = 1
            },
            new TemplateTask
            {
                Template = templateMarketing,
                Title = "Zapoznanie z księgą znaku i narzędziami analitycznymi",
                Description = "Przejrzyj Brand Book oraz uzyskaj dostęp do panelu kampanii i kalendarza publikacji.",
                Stage = OnboardingStage.Week1,
                TaskType = TaskType.Formal,
                Category = TaskCategory.Training,
                RequiresAttachment = false,
                RelativeDueDays = 5,
                SortOrder = 1
            });

        return new SeededTemplates(templateIt, templateMarketing);
    }
}
