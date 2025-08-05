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
#pragma warning disable CRR0050 // string.Compare can be used

public class PlatformServiceTests
{
    private static GameStoreDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GameStoreDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new GameStoreDbContext(options);
    }

    [Fact]
    public async Task CreatePlatformAsync_Should_AddPlatformToDatabase()
    {
        var mockLogger = new Mock<ILogger<PlatformService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new PlatformService(context, mockLogger.Object);
        var platform = new Platform { Id = Guid.NewGuid(), Type = "PC" };

        // Act
        await service.CreatePlatformAsync(platform);

        // Assert
        var result = await context.Platforms.FirstOrDefaultAsync();
        result.Should().NotBeNull();
        result!.Type.Should().Be("PC");
    }

    [Fact]
    public async Task GetPlatformAllAsync_Should_ReturnAllPlatforms()
    {
        var mockLogger = new Mock<ILogger<PlatformService>>();

        // Arrange
        using var context = CreateDbContext();
        context.Platforms.Add(new Platform { Id = Guid.NewGuid(), Type = "Console" });
        context.Platforms.Add(new Platform { Id = Guid.NewGuid(), Type = "Mobile" });
        await context.SaveChangesAsync();

        var service = new PlatformService(context, mockLogger.Object);

        // Act
        var platforms = await service.GetPlatformAllAsync();

        // Assert
        platforms.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetPlatformByIdAsync_Should_ReturnCorrectPlatform()
    {
        var mockLogger = new Mock<ILogger<PlatformService>>();

        // Arrange
        using var context = CreateDbContext();
        var id = Guid.NewGuid();
        var platform = new Platform { Id = id, Type = "VR" };
        context.Platforms.Add(platform);
        await context.SaveChangesAsync();

        var service = new PlatformService(context, mockLogger.Object);

        // Act
        var result = await service.GetPlatformByIdAsync(id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(id);
    }

    [Fact]
    public async Task UpdatePlatformAsync_Should_ModifyPlatformProperties()
    {
        var mockLogger = new Mock<ILogger<PlatformService>>();

        // Arrange
        using var context = CreateDbContext();
        var id = Guid.NewGuid();
        context.Platforms.Add(new Platform { Id = id, Type = "Old" });
        await context.SaveChangesAsync();

        var service = new PlatformService(context, mockLogger.Object);
        var updated = new Platform { Id = id, Type = "New" };

        // Act
        await service.UpdatePlatformAsync(updated);

        // Assert
        var result = await context.Platforms.FindAsync(id);
        result!.Type.Should().Be("New");
    }

    [Fact]
    public async Task DeletePlatformAsync_Should_RemovePlatform()
    {
        var mockLogger = new Mock<ILogger<PlatformService>>();

        // Arrange
        using var context = CreateDbContext();
        var id = Guid.NewGuid();
        context.Platforms.Add(new Platform { Id = id, Type = "ToDelete" });
        await context.SaveChangesAsync();

        var service = new PlatformService(context, mockLogger.Object);

        // Act
        await service.DeletePlatformAsync(id);

        // Assert
        var result = await context.Platforms.FindAsync(id);
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeletePlatformAsync_Should_Throw_If_NotFound()
    {
        var mockLogger = new Mock<ILogger<PlatformService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new PlatformService(context, mockLogger.Object);

        // Act
        Func<Task> act = async () => await service.DeletePlatformAsync(Guid.NewGuid());

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }
}