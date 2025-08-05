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

public class GenreServiceTests
{
    private static GameStoreDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GameStoreDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new GameStoreDbContext(options);

        context.Genres.AddRange(
            new Genre { Id = Guid.NewGuid(), Name = "Action" },
            new Genre { Id = Guid.NewGuid(), Name = "RPG" });

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task GetAllGenreAsync_ShouldReturnAllGenres()
    {
        var mockLogger = new Mock<ILogger<GenreService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GenreService(context, mockLogger.Object);

        // Act
        var result = await service.GetAllGenreAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetGenreByIdAsync_ShouldReturnGenre_WhenFound()
    {
        var mockLogger = new Mock<ILogger<GenreService>>();

        // Arrange
        using var context = CreateDbContext();
        var expectedGenre = await context.Genres.FirstAsync();
        var service = new GenreService(context, mockLogger.Object);

        // Act
        var result = await service.GetGenreByIdAsync(expectedGenre.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(expectedGenre.Id);
    }

    [Fact]
    public async Task CreateGenreAsync_ShouldAddGenre()
    {
        var mockLogger = new Mock<ILogger<GenreService>>();

        // Arrange
        using var context = CreateDbContext();
        var service = new GenreService(context, mockLogger.Object);
        var genre = new Genre { Name = "Strategy" };

        // Act
        var result = await service.CreateGenreAsync(genre);

        // Assert
        var allGenres = await context.Genres.ToListAsync();

        allGenres.Should().ContainSingle(g => g.Name == "Strategy");

        result.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public async Task UpdateGenreAsync_ShouldUpdateFields()
    {
        var mockLogger = new Mock<ILogger<GenreService>>();

        // Arrange
        using var context = CreateDbContext();
        var genre = await context.Genres.FirstAsync();
        var service = new GenreService(context, mockLogger.Object);
        var updated = new Genre { Id = genre.Id, Name = "Updated", ParentGenreId = null };

        // Act
        var result = await service.UpdateGenreAsync(updated);

        // Assert
        result.Name.Should().Be("Updated");
    }

    [Fact]
    public async Task DeleteGenreAsync_ShouldRemoveGenre()
    {
        var mockLogger = new Mock<ILogger<GenreService>>();

        // Arrange
        using var context = CreateDbContext();
        var genre = await context.Genres.FirstAsync();
        var service = new GenreService(context, mockLogger.Object);

        // Act
        await service.DeleteGenreAsync(genre.Id);

        // Assert
        (await context.Genres.FindAsync(genre.Id)).Should().BeNull();
    }

    [Fact]
    public async Task GetSubGenresByParentIdAsync_ShouldReturnSubGenres()
    {
        var mockLogger = new Mock<ILogger<GenreService>>();

        // Arrange
        using var context = CreateDbContext();
        var parent = new Genre { Id = Guid.NewGuid(), Name = "Parent" };
        var child = new Genre { Id = Guid.NewGuid(), Name = "Child", ParentGenreId = parent.Id };
        context.Genres.AddRange(parent, child);
        await context.SaveChangesAsync();

        var service = new GenreService(context, mockLogger.Object);

        // Act
        var result = await service.GetSubGenresByParentIdAsync(parent.Id);

        // Assert
        result.Should().ContainSingle(g => g.Name == "Child");
    }
}
