using FluentAssertions;
using GameStore.Data;
using GameStore.Data.Entities;
using GameStore.Data.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace GameStore.Tests;
#pragma warning disable CA1822 // Mark members as static
#pragma warning disable CRR0034 // An asynchronous method's name is missing an 'Async' suffix
#pragma warning disable CRR0035 // No CancellationToken parameter in the asynchronous method
#pragma warning disable SA1202 // Elements should be ordered by access
#pragma warning disable CRR0039 // The 'await' expression is missing a cancellation token

public class GameServiceTests
{
    private GameStoreDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GameStoreDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new GameStoreDbContext(options);

        context.Games.AddRange(
            new Game { Id = Guid.NewGuid(), Key = "game-1", Name = "Game 1" },
            new Game { Id = Guid.NewGuid(), Key = "game-2", Name = "Game 2" });
        context.SaveChanges();

        return context;
    }

    [Fact]

    public async Task GetTotalGamesCountAsync_ShouldReturnCorrectCount()
    {
        var mockLogger = new Mock<ILogger<GameService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GameService(context, mockLogger.Object);

        // Act
        var count = await service.GetTotalGamesCountAsync();

        // Assert
        count.Should().Be(2);
    }

    [Fact]
    public async Task GetGameByKeyAsync_ShouldReturnCorrectGame()
    {
        var mockLogger = new Mock<ILogger<GameService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GameService(context, mockLogger.Object);

        // Act
        var game = await service.GetGameByKeyAsync("game-1");

        // Assert
        game.Should().NotBeNull();
        game!.Name.Should().Be("Game 1");
    }

    [Fact]
    public async Task CreateGameAsync_ShouldAddGameToDb()
    {
        var mockLogger = new Mock<ILogger<GameService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GameService(context, mockLogger.Object);

        var newGame = new Game
        {
            Key = "game-3",
            Name = "Game 3",
        };

        // Act
        var createdGame = await service.CreateGameAsync(newGame);

        // Assert
        (await context.Games.CountAsync()).Should().Be(3);
        createdGame.Id.Should().NotBe(Guid.Empty);
        createdGame.Name.Should().Be("Game 3");
    }

    [Fact]
    public async Task DeleteGameAsync_ShouldRemoveGame()
    {
        var mockLogger = new Mock<ILogger<GameService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GameService(context, mockLogger.Object);
        var gameToDelete = await context.Games.FirstAsync();

        // Act
        await service.DeleteGameAsync(gameToDelete.Id);

        // Assert
        (await context.Games.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task GetGameByIdAsync_ShouldReturnNull_WhenNotFound()
    {
        var mockLogger = new Mock<ILogger<GameService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GameService(context, mockLogger.Object);
        var id = Guid.NewGuid();

        // Act
        var game = await service.GetGameByIdAsync(id);

        // Assert
        game.Should().BeNull();
    }
}
#pragma warning restore CA1822 // Mark members as static
#pragma warning restore SA1202 // Elements should be ordered by access
#pragma warning restore CRR0035 // No CancellationToken parameter in the asynchronous method
#pragma warning restore CRR0034 // An asynchronous method's name is missing an 'Async' suffix
#pragma warning restore CRR0039 // The 'await' expression is missing a cancellation token
