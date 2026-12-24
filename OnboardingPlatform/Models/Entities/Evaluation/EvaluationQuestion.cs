using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.Entities;

public class EvaluationQuestion
{
    public int Id { get; set; }
    public Guid EvaluationId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public QuestionType QuestionType { get; set; }
    public int SortOrder { get; set; } = 0;

    // Relacje
    public Evaluation Evaluation { get; set; } = null!;
    public ICollection<EvaluationOption> Options { get; set; } = new List<EvaluationOption>();
    public ICollection<EvaluationAnswer> Answers { get; set; } = new List<EvaluationAnswer>();
}
