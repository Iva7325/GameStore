using GameStore.Data.Repository.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GameStore.Tests.TestServerStartup;
public class TestStartup
{
#pragma warning disable CA1822 // Mark members as static
#pragma warning disable S2325 // Methods and properties that don't access instance data should be static
    public void ConfigureServices(IServiceCollection services)
    {
        var mockGameService = new Mock<IGameService>();
        mockGameService.Setup(s => s.GetTotalGamesCountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(5);

        services.AddSingleton(mockGameService.Object);

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyHeader()
                       .AllowAnyMethod()
                       .WithExposedHeaders("x-total-numbers-of-games");
            });
        });

        services.AddControllers();
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseRouting();
        app.UseCors();
        app.UseMiddleware<WebApi.Middleware.TotalGamesCountHeaderMiddleware>();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapGet("/test", async context =>
            {
                await context.Response.WriteAsync("ok", default);
            });
        });
    }
}

#pragma warning restore S2325 // Methods and properties that don't access instance data should be static
#pragma warning restore CA1822 // Mark members as static
