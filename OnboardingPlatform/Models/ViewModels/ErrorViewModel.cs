namespace OnboardingPlatform.Models.ViewModels;

public class ErrorViewModel
{
    public int StatusCode { get; set; } = 500;
    public string Message { get; set; } = "Wystąpił nieoczekiwany błąd serwera.";
}
