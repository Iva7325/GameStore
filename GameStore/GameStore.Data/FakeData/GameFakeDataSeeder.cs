using Bogus;
using GameStore.Data.Entities;
using GameStore.Data.Helper;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data.FakeData;
public class GameFakeDataSeeder(GameStoreDbContext context)
{
    private readonly GameStoreDbContext _context = context;

    public async Task SeedGamesAsync(int totalGames = 100_000, int batchSize = 1000)
    {
        _context.ChangeTracker.AutoDetectChangesEnabled = false;

        // Load supporting data
        var allGenres = await _context.Genres.AsNoTracking().ToListAsync();
        var allPlatforms = await _context.Platforms.AsNoTracking().ToListAsync();
        var allPublishers = await _context.Publishers.AsNoTracking().ToListAsync();

        if (allGenres.Count == 0 || allPlatforms.Count == 0 || allPublishers.Count == 0)
        {
            Console.WriteLine("Ensure genres, platforms, and publishers are seeded first.");
            return;
        }

        var faker = new Faker();

        var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < totalGames / batchSize; i++)
        {
            var games = new List<Game>();

            while (games.Count < batchSize)
            {
                var name = faker.Commerce.ProductName() + " " + faker.Commerce.Random.Int();

                // Ensure name uniqueness
                if (!usedNames.Add(name))
                {
                    continue;
                }

                var publisher = faker.PickRandom(allPublishers);

                var game = new Game
                {
                    Id = Guid.NewGuid(),
                    Name = name,
                    Description = faker.Lorem.Paragraphs(1),
                    Price = Math.Round(faker.Random.Double(10, 100), 2),
                    UnitInStock = faker.Random.Int(0, 1000),
                    Discount = faker.Random.Int(0, 20),
                    PublisherId = publisher.Id,
                };

                game.Key = GameHelper.GetOrGenerateKey(game);

                var selectedGenres = faker.PickRandom(allGenres, 2).ToList();
                game.GameGenres =
                    [.. selectedGenres.Select(g => new GameGenre { GameId = game.Id, GenreId = g.Id })];

                var selectedPlatforms = faker.PickRandom(allPlatforms, 1).ToList();
                game.GamePlatforms =
                    [.. selectedPlatforms.Select(p => new GamePlatform { GameId = game.Id, PlatformId = p.Id })];

                games.Add(game);
            }

            _context.Games.AddRange(games);
            await _context.SaveChangesAsync();

            Console.WriteLine($"Inserted batch {i + 1}/{totalGames / batchSize}");
        }

        Console.WriteLine("✅ Completed inserting 100,000 games.");
    }
}
