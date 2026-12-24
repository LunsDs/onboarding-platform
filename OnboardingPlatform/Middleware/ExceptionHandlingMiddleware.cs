using Microsoft.AspNetCore.Http.Features;
using OnboardingPlatform.Exceptions;

namespace OnboardingPlatform.Middleware;

public class ExceptionHandlingMiddleware
{
    public const string StatusCodeKey = "ErrorStatusCode";
    public const string MessageKey = "ErrorMessage";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Błąd aplikacji ({StatusCode}): {Message}", ex.StatusCode, ex.Message);

            await RenderErrorPageAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Nieoczekiwany błąd podczas obsługi żądania {Path}.", context.Request.Path);

            await RenderErrorPageAsync(context, StatusCodes.Status500InternalServerError, "Nieoczekiwany błąd podczas obsługi żądania.");
        }
    }

    private async Task RenderErrorPageAsync(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;

        context.Items[StatusCodeKey] = statusCode;
        context.Items[MessageKey] = message;

        context.SetEndpoint(null);
        context.Features.Get<IRouteValuesFeature>()?.RouteValues.Clear();

        context.Request.Path = "/Dashboard/Error";
        context.Request.QueryString = QueryString.Empty;
        context.Request.Method = HttpMethods.Get;

        await _next(context);
    }
}
