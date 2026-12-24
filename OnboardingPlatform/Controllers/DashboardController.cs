using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnboardingPlatform.Middleware;
using OnboardingPlatform.Models.ViewModels;
using OnboardingPlatform.Services.Interfaces;

namespace OnboardingPlatform.Controllers;

public class DashboardController : Controller
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        Guid? currentUserId = Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsedId)
            ? parsedId
            : null;

        var model = await _dashboardService.GetDashboardAsync(currentUserId);
        return View(model);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        var resolvedCode = HttpContext.Items[ExceptionHandlingMiddleware.StatusCodeKey] as int?
            ?? statusCode
            ?? StatusCodes.Status500InternalServerError;

        var customMessage = HttpContext.Items[ExceptionHandlingMiddleware.MessageKey] as string;

        var defaultMessage = resolvedCode switch
        {
            StatusCodes.Status400BadRequest => "Przesłane dane żądania są nieprawidłowe.",
            StatusCodes.Status401Unauthorized => "Zaloguj się, aby uzyskać dostęp do tej strony.",
            StatusCodes.Status403Forbidden => "Nie masz uprawnień do wyświetlenia tego zasobu.",
            StatusCodes.Status404NotFound => "Nie znaleziono strony o podanym adresie.",
            _ => "Nieoczekiwany błąd podczas obsługi żądania."
        };

        Response.StatusCode = resolvedCode;

        return View(new ErrorViewModel
        {
            StatusCode = resolvedCode,
            Message = string.IsNullOrWhiteSpace(customMessage) ? defaultMessage : customMessage
        });
    }
}
