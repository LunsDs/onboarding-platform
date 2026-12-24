using OnboardingPlatform.Models.Enums;

namespace OnboardingPlatform.Models.ViewModels.Dashboard;

public class MentorCardViewModel
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? TeamsLink { get; set; }
    public AvailabilityStatus Availability { get; set; }
    public string AvailabilityLabel { get; set; } = string.Empty;
    public string AvailabilityCssClass { get; set; } = string.Empty;

    public string PrimaryContactUrl => !string.IsNullOrWhiteSpace(TeamsLink)
        ? TeamsLink
        : $"mailto:{Email}";

    public bool HasTeamsLink => !string.IsNullOrWhiteSpace(TeamsLink);
}
