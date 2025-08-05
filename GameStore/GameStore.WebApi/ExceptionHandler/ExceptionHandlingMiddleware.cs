using System.Net;
using System.Text.Json;

namespace GameStore.WebApi.ExceptionHandler;

public class ExceptionHandlingMiddleware(
    RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;
    private readonly IHostEnvironment _env = env;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context); // Proceed to next middleware
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
                InnerExceptionMessage = _env.IsDevelopment() ? ex.InnerException?.Message : "An internal unexpected error occurred.",
                Details = _env.IsDevelopment() ? ex.StackTrace : null,
            };

            var json = JsonSerializer.Serialize(response);

            await context.Response.WriteAsync(json, default);
        }
    }
}
