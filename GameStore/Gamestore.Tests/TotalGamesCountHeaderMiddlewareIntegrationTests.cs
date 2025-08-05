using GameStore.Tests.TestServerStartup;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;

namespace GameStore.Tests;
public class TotalGamesCountHeaderMiddlewareIntegrationTests
{
    [Fact]
#pragma warning disable CRR0034 // An asynchronous method's name is missing an 'Async' suffix
#pragma warning disable CRR0035 // No CancellationToken parameter in the asynchronous method
    public async Task Middleware_Adds_XTotalNumbersOfGames_Header()
#pragma warning restore CRR0035 // No CancellationToken parameter in the asynchronous method
#pragma warning restore CRR0034 // An asynchronous method's name is missing an 'Async' suffix
    {
        // Arrange
        var builder = new WebHostBuilder()
            .UseStartup<TestStartup>();

        var server = new TestServer(builder);
        var client = server.CreateClient();

        // Act
        var response = await client.GetAsync("/test");

        // Assert
        Assert.True(response.Headers.Contains("x-total-numbers-of-games"));
        var headerValue = response.Headers.GetValues("x-total-numbers-of-games");
        Assert.Contains("5", headerValue);
    }
}
