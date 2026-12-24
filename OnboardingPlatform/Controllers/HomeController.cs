using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnboardingPlatform.Middleware;
using OnboardingPlatform.Models.ViewModels;

namespace OnboardingPlatform.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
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
