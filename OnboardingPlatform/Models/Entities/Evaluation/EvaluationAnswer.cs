namespace OnboardingPlatform.Models.Entities;

public class EvaluationAnswer
{
    public int Id { get; set; }
    public Guid AssignmentId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }
    public int? RatingValue { get; set; }
    public string? TextAnswer { get; set; }

    // Relacje
    public EvaluationAssignment Assignment { get; set; } = null!;
    public EvaluationQuestion Question { get; set; } = null!;
    public EvaluationOption? SelectedOption { get; set; }
}
