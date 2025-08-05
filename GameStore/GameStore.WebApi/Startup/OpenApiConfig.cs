using GameStore.WebApi.ExceptionHandler;
using GameStore.WebApi.Middleware;
using Microsoft.OpenApi.Models;

namespace GameStore.WebApi.Startup;

public static class OpenApiConfig
{
    public static void AddOpenApi(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "GameStore API",
                Version = "v1",
                Description = "API for GameStore",
            });
        });
    }

    public static void UseOpenApi(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();

            app.Use(async (context, next) =>
            {
                Console.WriteLine($"Request Path: {context.Request.Path}");
                await next();
            });
        }
    }

    public static void UseExceptionHandling(this WebApplication app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
    }

    public static void UseTotalGamesCountHeader(this WebApplication app)
    {
        app.UseMiddleware<TotalGamesCountHeaderMiddleware>();
    }

    public static void UseCorsService(this WebApplication app)
    {
        app.UseCors("AllowAllOrigins");
    }

    public static void UseRequestLogging(this WebApplication app)
    {
        app.UseMiddleware<RequestLoggingMiddleware>();
    }

    public static void AddBearerToAuthenticationString(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                context.Request.Headers.Authorization = $"Bearer {authHeader}";
            }

            await next();
        });
    }
}
