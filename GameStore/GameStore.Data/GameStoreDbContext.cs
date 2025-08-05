using GameStore.Data.Entities;
using GameStore.Data.PredefinedValues;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data;

public class GameStoreDbContext(DbContextOptions<GameStoreDbContext> options) : DbContext(options)
{
    public DbSet<Game> Games { get; set; }

    public DbSet<Genre> Genres { get; set; }

    public DbSet<Platform> Platforms { get; set; }

    public DbSet<GameGenre> GameGenres { get; set; }

    public DbSet<GamePlatform> GamePlatforms { get; set; }

    public DbSet<Publisher> Publishers { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderGame> OrderGames { get; set; }

    public DbSet<Comment> Comments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Game configuration
        modelBuilder.Entity<Game>(entity =>
        {
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Name).IsRequired().HasMaxLength(50);
            entity.Property(g => g.Key).IsRequired().HasMaxLength(50);
            entity.HasIndex(g => g.Key).IsUnique();
            entity.Property(g => g.Description).HasMaxLength(500);
            entity.Property(g => g.Price).IsRequired();
            entity.Property(g => g.UnitInStock).IsRequired();
            entity.Property(g => g.Discount).IsRequired();
            entity.Property(g => g.PublisherId).IsRequired();

            entity.HasOne(g => g.Publisher)
                  .WithMany(p => p.Games)
                  .HasForeignKey(g => g.PublisherId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Publisher configuration
        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.CompanyName).IsRequired().HasMaxLength(200);
            entity.HasIndex(p => p.CompanyName).IsUnique();

            entity.Property(p => p.HomePage).HasMaxLength(500);
            entity.Property(p => p.Description).HasMaxLength(1000);
        });

        // Genre configuration
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.HasKey(g => g.Id);

            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(g => g.Name).IsUnique();

            entity.HasOne(g => g.ParentGenre)
                  .WithMany(g => g.SubGenres)
                  .HasForeignKey(g => g.ParentGenreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Platform configuration
        modelBuilder.Entity<Platform>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Type).IsRequired().HasMaxLength(50);
            entity.HasIndex(p => p.Type).IsUnique();
        });

        // GameGenre configuration (many-to-many)
        modelBuilder.Entity<GameGenre>(entity =>
        {
            entity.HasKey(gg => new { gg.GameId, gg.GenreId });

            entity.HasOne(gg => gg.Game)
                  .WithMany(g => g.GameGenres)
                  .HasForeignKey(gg => gg.GameId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(gg => gg.Genre)
                  .WithMany(g => g.GameGenres)
                  .HasForeignKey(gg => gg.GenreId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // GamePlatform configuration (many-to-many)
        modelBuilder.Entity<GamePlatform>(entity =>
        {
            entity.HasKey(gp => new { gp.GameId, gp.PlatformId });

            entity.HasOne(gp => gp.Game)
                  .WithMany(g => g.GamePlatforms)
                  .HasForeignKey(gp => gp.GameId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(gp => gp.Platform)
                  .WithMany(p => p.GamePlatforms)
                  .HasForeignKey(gp => gp.PlatformId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Comment (self-referencing)
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Body).IsRequired().HasMaxLength(1000);

            entity.HasOne(c => c.ParentComment)
                  .WithMany(c => c.Replies)
                  .HasForeignKey(c => c.ParentCommentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Game)
                  .WithMany(g => g.Comments)
                  .HasForeignKey(c => c.GameId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Order configuration
        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Date).IsRequired(false);
            entity.Property(o => o.CustomerId).IsRequired();
            entity.Property(o => o.Status).IsRequired();

            entity.HasMany(o => o.OrderGames)
                  .WithOne(og => og.Order)
                  .HasForeignKey(og => og.OrderId);
        });

        // OrderGame configuration
        modelBuilder.Entity<OrderGame>(entity =>
        {
            entity.HasKey(og => new { og.OrderId, og.ProductId });

            entity.Property(og => og.Price).IsRequired();
            entity.Property(og => og.Quantity).IsRequired();
            entity.Property(og => og.Discount).IsRequired(false);

            entity.HasOne(og => og.Game)
                  .WithMany()
                  .HasForeignKey(og => og.ProductId);

            entity.HasIndex(og => new { og.OrderId, og.ProductId }).IsUnique();
        });

        // Seeding Genres
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = GenreIds.Strategy, Name = "Strategy" },
            new Genre { Id = GenreIds.RTS, Name = "RTS", ParentGenreId = GenreIds.Strategy },
            new Genre { Id = GenreIds.TBS, Name = "TBS", ParentGenreId = GenreIds.Strategy },
            new Genre { Id = GenreIds.RPG, Name = "RPG", ParentGenreId = GenreIds.Strategy },
            new Genre { Id = GenreIds.Sports, Name = "Sports" },
            new Genre { Id = GenreIds.Races, Name = "Races", ParentGenreId = GenreIds.Sports },
            new Genre { Id = GenreIds.Rally, Name = "Rally", ParentGenreId = GenreIds.Sports },
            new Genre { Id = GenreIds.Arcade, Name = "Arcade", ParentGenreId = GenreIds.Sports },
            new Genre { Id = GenreIds.Formula, Name = "Formula", ParentGenreId = GenreIds.Sports },
            new Genre { Id = GenreIds.OffRoad, Name = "Off-road", ParentGenreId = GenreIds.Sports },
            new Genre { Id = GenreIds.Action, Name = "Action" },
            new Genre { Id = GenreIds.FPS, Name = "FPS", ParentGenreId = GenreIds.Action },
            new Genre { Id = GenreIds.TPS, Name = "TPS", ParentGenreId = GenreIds.Action },
            new Genre { Id = GenreIds.Adventure, Name = "Adventure" },
            new Genre { Id = GenreIds.PuzzleAndSkill, Name = "Puzzle & Skill" });

        // Seeding Platforms
        modelBuilder.Entity<Platform>().HasData(
            new Platform { Id = PlatformIds.Mobile, Type = "Mobile" },
            new Platform { Id = PlatformIds.Browser, Type = "Browser" },
            new Platform { Id = PlatformIds.Desktop, Type = "Desktop" },
            new Platform { Id = PlatformIds.Console, Type = "Console" });

        // Seed Publishers
        modelBuilder.Entity<Publisher>().HasData(
            new Publisher
            {
                Id = PublisherIds.EpicGames,
                CompanyName = "Epic Games",
                HomePage = "https://www.epicgames.com",
                Description = "American video game and software developer and publisher.",
            },
            new Publisher
            {
                Id = PublisherIds.ValveCorp,
                CompanyName = "Valve Corporation",
                HomePage = "https://www.valvesoftware.com",
                Description = "Developer of games like Half-Life and the Steam platform.",
            },
            new Publisher
            {
                Id = PublisherIds.CDProject,
                CompanyName = "CD Projekt",
                HomePage = "https://www.cdprojekt.com",
                Description = "Polish video game developer, publisher, and distributor.",
            });
    }
}
