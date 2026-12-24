namespace OnboardingPlatform.Models.Entities;

public class EvaluationOption
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; } = false;
    public int SortOrder { get; set; } = 0;

    // Relacje
    public EvaluationQuestion Question { get; set; } = null!;
    public ICollection<EvaluationAnswer> SelectedInAnswers { get; set; } = new List<EvaluationAnswer>();
}
