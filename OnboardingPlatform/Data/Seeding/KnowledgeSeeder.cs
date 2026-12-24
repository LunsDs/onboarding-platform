using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal sealed record SeededKnowledge(
    KnowledgeArticle ArticleVpn,
    KnowledgeArticle ArticleGit,
    KnowledgeArticle ArticleLeave);

internal static class KnowledgeSeeder
{
    public static SeededKnowledge Seed(AppDbContext context, SeededUsers users, DateTime now)
    {
        var articleVpn = new KnowledgeArticle
        {
            Category = KnowledgeCategory.It,
            Title = "Konfiguracja VPN i pierwszego logowania",
            ContentHtml = "<h2>Dostęp do sieci firmowej</h2><p>Pobierz klienta VPN z portalu IT, zaloguj się służbowym adresem e-mail i zatwierdź logowanie w aplikacji Authenticator.</p>",
            Status = ContentStatus.Published,
            Author = users.MentorMarek,
            LastModifiedBy = users.MentorMarek,
            PublishedAt = now.AddDays(-30),
            UpdatedAt = now.AddDays(-15)
        };

        var articleGit = new KnowledgeArticle
        {
            Category = KnowledgeCategory.Tools,
            Title = "Standardy pracy z Git i Pull Requestami",
            ContentHtml = "<h2>Przepływ pracy</h2><p>Każde zadanie realizujemy na osobnym branchu <code>feature/...</code>, a przed utworzeniem PR robimy rebase na najnowszy <code>develop</code>.</p>",
            Status = ContentStatus.Published,
            Author = users.MentorMarek,
            LastModifiedBy = users.Leader,
            PublishedAt = now.AddDays(-25),
            UpdatedAt = now.AddDays(-10)
        };

        var articleLeave = new KnowledgeArticle
        {
            Category = KnowledgeCategory.Hr,
            Title = "Zasady zgłaszania urlopów i pracy zdalnej",
            ContentHtml = "<h2>Wnioski urlopowe</h2><p>Wnioski urlopowe składamy w systemie kadrowym minimum 3 dni robocze wcześniej po uzgodnieniu z Team Leaderem.</p>",
            Status = ContentStatus.Published,
            Author = users.Hr,
            LastModifiedBy = users.Hr,
            PublishedAt = now.AddDays(-28),
            UpdatedAt = now.AddDays(-28)
        };

        var articleDraft = new KnowledgeArticle
        {
            Category = KnowledgeCategory.Procedures,
            Title = "Procedura raportowania incydentów bezpieczeństwa (szkic)",
            ContentHtml = "<p>Wersja robocza instrukcji zgłaszania podejrzanych wiadomości e-mail i incydentów sprzętowych.</p>",
            Status = ContentStatus.Draft,
            Author = users.Hr,
            LastModifiedBy = users.Hr,
            UpdatedAt = now.AddDays(-1)
        };

        context.KnowledgeArticles.AddRange(articleVpn, articleGit, articleLeave, articleDraft);

        context.FaqItems.AddRange(
            new FaqItem
            {
                Category = KnowledgeCategory.Hr,
                Question = "Kiedy otrzymam kartę dostępu do biura?",
                Answer = "Kartę odbierzesz pierwszego dnia w recepcji po podpisaniu listy obecności i szkoleniu BHP.",
                Status = FaqStatus.Published,
                SortOrder = 1,
                AskedBy = users.EmpJan,
                AnsweredBy = users.Hr,
                ApprovedByHr = users.Hr,
                CreatedAt = now.AddDays(-20),
                UpdatedAt = now.AddDays(-19)
            },
            new FaqItem
            {
                Category = KnowledgeCategory.Benefits,
                Question = "Od kiedy mogę aktywować kartę sportową i pakiet medyczny?",
                Answer = "Zapisy odbywają się do 20. dnia miesiąca ze skutkiem od 1. dnia kolejnego miesiąca kalendarzowego.",
                Status = FaqStatus.Published,
                SortOrder = 2,
                AnsweredBy = users.Hr,
                ApprovedByHr = users.Hr,
                CreatedAt = now.AddDays(-18),
                UpdatedAt = now.AddDays(-18)
            },
            new FaqItem
            {
                Category = KnowledgeCategory.It,
                Question = "Gdzie zgłosić prośbę o dodatkowy monitor do pracy zdalnej?",
                Answer = "Wystarczy utworzyć zgłoszenie w portalu Helpdesk IT w kategorii Sprzęt i podać adres wysyłki.",
                Status = FaqStatus.Answered,
                SortOrder = 3,
                AskedBy = users.EmpJan,
                AnsweredBy = users.MentorMarek,
                CreatedAt = now.AddDays(-3),
                UpdatedAt = now.AddDays(-2)
            },
            new FaqItem
            {
                Category = KnowledgeCategory.Leave,
                Question = "Czy mogę wykorzystać urlop w pierwszym miesiącu pracy?",
                Status = FaqStatus.Pending,
                SortOrder = 4,
                AskedBy = users.EmpAnna,
                CreatedAt = now.AddDays(-1),
                UpdatedAt = now.AddDays(-1)
            });

        context.GlossaryTerms.AddRange(
            new GlossaryTerm
            {
                Term = "VPN",
                Synonyms = "Virtual Private Network, tunel firmowy",
                Definition = "Szyfrowane połączenie z siecią wewnętrzną firmy wymagane przy pracy zdalnej.",
                UsageExample = "Przed połączeniem z bazą testową upewnij się, że masz włączony VPN.",
                Author = users.MentorMarek,
                LastModifiedBy = users.MentorMarek,
                CreatedAt = now.AddDays(-30),
                UpdatedAt = now.AddDays(-30)
            },
            new GlossaryTerm
            {
                Term = "PR",
                Synonyms = "Pull Request, Merge Request",
                Definition = "Prośba o przegląd kodu i scalenie zmian z gałęzi roboczej do głównej gałęzi projektu.",
                UsageExample = "Wystaw PR do gałęzi develop i przypisz mentora jako recenzenta.",
                Author = users.MentorMarek,
                LastModifiedBy = users.MentorMarek,
                CreatedAt = now.AddDays(-25),
                UpdatedAt = now.AddDays(-25)
            },
            new GlossaryTerm
            {
                Term = "Daily Stand-up",
                Synonyms = "Daily, poranna synchronizacja",
                Definition = "Krótkie, maksymalnie 15-minutowe spotkanie zespołu w celu omówienia postępów i blokerów.",
                UsageExample = "Nasze Daily odbywa się codziennie o 9:30 na MS Teams.",
                Author = users.Leader,
                LastModifiedBy = users.Leader,
                CreatedAt = now.AddDays(-24),
                UpdatedAt = now.AddDays(-24)
            },
            new GlossaryTerm
            {
                Term = "BHP",
                Synonyms = "Bezpieczeństwo i Higiena Pracy",
                Definition = "Obowiązkowe szkolenie wstępne z zasad bezpiecznej pracy wykonywane pierwszego dnia.",
                UsageExample = "Zaświadczenie ze szkolenia BHP należy wgrać jako załącznik w checkliście.",
                Author = users.Hr,
                LastModifiedBy = users.Hr,
                CreatedAt = now.AddDays(-22),
                UpdatedAt = now.AddDays(-22)
            },
            new GlossaryTerm
            {
                Term = "1-on-1",
                Synonyms = "Spotkanie indywidualne, One-on-One",
                Definition = "Regularna rozmowa indywidualna nowego pracownika z mentorem dotycząca postępów i pytań.",
                UsageExample = "W piątek o 11:00 mamy pierwsze spotkanie 1-on-1 podsumowujące tydzień.",
                Author = users.Hr,
                LastModifiedBy = users.Hr,
                CreatedAt = now.AddDays(-20),
                UpdatedAt = now.AddDays(-20)
            });

        return new SeededKnowledge(articleVpn, articleGit, articleLeave);
    }
}
