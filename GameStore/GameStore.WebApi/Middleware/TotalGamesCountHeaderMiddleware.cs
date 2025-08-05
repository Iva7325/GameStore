using GameStore.Data.Repository.Interfaces;

namespace GameStore.WebApi.Middleware;

public class TotalGamesCountHeaderMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
{
    private readonly RequestDelegate _next = next;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    public async Task InvokeAsync(HttpContext context)
    {
        using var scope = _scopeFactory.CreateScope();
        var gameService = scope.ServiceProvider.GetRequiredService<IGameService>();
        var totalGames = await gameService.GetTotalGamesCountAsync(default);

        context.Response.OnStarting(() =>
        {
            context.Response.Headers["x-total-numbers-of-games"] = totalGames.ToString();
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
