using OnboardingPlatform.Models.Entities;
using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Data.Seeding;

internal sealed record SeededEvaluations(Evaluation EvalSurvey);

internal static class EvaluationSeeder
{
    public static SeededEvaluations Seed(
        AppDbContext context,
        SeededUsers users,
        SeededOnboarding onboarding,
        DateTime now)
    {
        var evalQuiz = new Evaluation
        {
            Title = "Quiz z bezpieczeństwa IT i standardów pracy",
            Description = "Krótki test weryfikujący znajomość podstawowych zasad bezpieczeństwa oraz przepływu Git.",
            Type = EvaluationType.Quiz,
            PassingScorePercent = 80,
            IsActive = true,
            CreatedBy = users.Hr,
            CreatedAt = now.AddDays(-25)
        };

        var evalSurvey = new Evaluation
        {
            Title = "Ankieta satysfakcji po pierwszym tygodniu wdrożenia",
            Description = "Pomóż nam ulepszyć proces onboardingu i współpracę z mentorem.",
            Type = EvaluationType.OnboardingSurvey,
            PassingScorePercent = null,
            IsActive = true,
            CreatedBy = users.Hr,
            CreatedAt = now.AddDays(-25)
        };

        context.Evaluations.AddRange(evalQuiz, evalSurvey);

        var q1 = new EvaluationQuestion
        {
            Evaluation = evalQuiz,
            QuestionText = "Co należy zrobić przed wystawieniem Pull Requesta na gałąź develop?",
            QuestionType = QuestionType.SingleChoice,
            SortOrder = 1
        };

        var q2 = new EvaluationQuestion
        {
            Evaluation = evalQuiz,
            QuestionText = "Które z poniższych narzędzi są wymagane do bezpiecznej pracy zdalnej?",
            QuestionType = QuestionType.MultipleChoice,
            SortOrder = 2
        };

        var q3 = new EvaluationQuestion
        {
            Evaluation = evalSurvey,
            QuestionText = "Jak oceniasz przejrzystość checklisty wdrożeniowej w skali 1–5?",
            QuestionType = QuestionType.Scale1To5,
            SortOrder = 1
        };

        var q4 = new EvaluationQuestion
        {
            Evaluation = evalSurvey,
            QuestionText = "Jak oceniasz wsparcie i dostępność swojego mentora w skali 1–5?",
            QuestionType = QuestionType.Scale1To5,
            SortOrder = 2
        };

        var q5 = new EvaluationQuestion
        {
            Evaluation = evalSurvey,
            QuestionText = "Co możemy usprawnić w pierwszym tygodniu wdrożenia?",
            QuestionType = QuestionType.OpenText,
            SortOrder = 3
        };

        context.EvaluationQuestions.AddRange(q1, q2, q3, q4, q5);

        var optQ1A = new EvaluationOption { Question = q1, OptionText = "Wykonać rebase na najnowszy develop i sprawdzić budowanie projektu", IsCorrect = true, SortOrder = 1 };
        var optQ1B = new EvaluationOption { Question = q1, OptionText = "Wypchnąć zmiany bezpośrednio na gałąź main z flagą --force", IsCorrect = false, SortOrder = 2 };
        var optQ1C = new EvaluationOption { Question = q1, OptionText = "Usunąć wszystkie migracje bazy danych", IsCorrect = false, SortOrder = 3 };

        var optQ2A = new EvaluationOption { Question = q2, OptionText = "Klient VPN firmowy", IsCorrect = true, SortOrder = 1 };
        var optQ2B = new EvaluationOption { Question = q2, OptionText = "Uwierzytelnianie dwuskładnikowe (MFA)", IsCorrect = true, SortOrder = 2 };
        var optQ2C = new EvaluationOption { Question = q2, OptionText = "Udostępnianie hasła na czacie grupowym", IsCorrect = false, SortOrder = 3 };

        context.EvaluationOptions.AddRange(optQ1A, optQ1B, optQ1C, optQ2A, optQ2B, optQ2C);

        var assignmentJanQuiz = new EvaluationAssignment
        {
            Evaluation = evalQuiz,
            Employee = users.EmpJan,
            Process = onboarding.ProcessJan,
            AssignedBy = users.Hr,
            Status = EvaluationStatus.Completed,
            ScorePercent = 100.00m,
            GeneralComment = "Jasne i przydatne pytania.",
            AssignedAt = now.AddDays(-5),
            StartedAt = now.AddDays(-4).AddHours(1),
            CompletedAt = now.AddDays(-4).AddHours(1).AddMinutes(12)
        };

        var assignmentJanSurvey = new EvaluationAssignment
        {
            Evaluation = evalSurvey,
            Employee = users.EmpJan,
            Process = onboarding.ProcessJan,
            AssignedBy = users.Hr,
            Status = EvaluationStatus.Assigned,
            AssignedAt = now.AddDays(-1)
        };

        var assignmentAnnaQuiz = new EvaluationAssignment
        {
            Evaluation = evalQuiz,
            Employee = users.EmpAnna,
            Process = onboarding.ProcessAnna,
            AssignedBy = users.Hr,
            Status = EvaluationStatus.InProgress,
            AssignedAt = now.AddDays(-1),
            StartedAt = now.AddHours(-1)
        };

        context.EvaluationAssignments.AddRange(assignmentJanQuiz, assignmentJanSurvey, assignmentAnnaQuiz);

        context.EvaluationAnswers.AddRange(
            new EvaluationAnswer { Assignment = assignmentJanQuiz, Question = q1, SelectedOption = optQ1A },
            new EvaluationAnswer { Assignment = assignmentJanQuiz, Question = q2, SelectedOption = optQ2A },
            new EvaluationAnswer { Assignment = assignmentJanQuiz, Question = q2, SelectedOption = optQ2B });

        context.MentorAssessments.AddRange(
            new MentorAssessment
            {
                Process = onboarding.ProcessJan,
                Employee = users.EmpJan,
                Mentor = users.MentorMarek,
                SkillArea = "Konfiguracja środowiska i Git",
                Rating = 5,
                Readiness = ReadinessLevel.Ready,
                AreasForImprovement = "Brak uwag — bardzo szybkie wdrożenie techniczne.",
                AssessedAt = now.AddDays(-3)
            },
            new MentorAssessment
            {
                Process = onboarding.ProcessJan,
                Employee = users.EmpJan,
                Mentor = users.MentorMarek,
                SkillArea = "Architektura ASP.NET Core MVC i EF Core",
                Rating = 4,
                Readiness = ReadinessLevel.NeedsSupport,
                AreasForImprovement = "Warto jeszcze poćwiczyć konfigurację relacji w Fluent API.",
                AssessedAt = now.AddDays(-1)
            });

        return new SeededEvaluations(evalSurvey);
    }
}
