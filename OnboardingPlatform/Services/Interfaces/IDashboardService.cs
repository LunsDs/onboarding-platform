using OnboardingPlatform.Models.ViewModels.Dashboard;

namespace OnboardingPlatform.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync(Guid? currentUserId);
}
