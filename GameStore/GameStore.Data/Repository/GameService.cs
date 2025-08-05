using GameStore.Data.DTO;
using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Repository;

public class GameService(GameStoreDbContext context, ILogger<GameService> logger) : IGameService
{
    private readonly GameStoreDbContext _context = context;
    private readonly ILogger<GameService> _logger = logger;

    public async Task<GamePagedResult> GetFilteredGamesAsync(GameFilterQuery query, CancellationToken token)
    {
        var gamesQuery = _context.Games
            .AsNoTracking()
            .Include(g => g.Publisher)
            .Include(g => g.GameGenres).ThenInclude(gg => gg.Genre)
            .Include(g => g.GamePlatforms).ThenInclude(gp => gp.Platform)
            .AsQueryable();

        // Filtering
        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            gamesQuery = gamesQuery.Where(g => g.Name.Contains(query.Name));
        }

        if (query.MinPrice is not null)
        {
            gamesQuery = gamesQuery.Where(g => g.Price >= query.MinPrice);
        }

        if (query.MaxPrice is not null)
        {
            gamesQuery = gamesQuery.Where(g => g.Price <= query.MaxPrice);
        }

        if (query.PublisherIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => query.PublisherIds.Contains(g.PublisherId));
        }

        if (query.GenreIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => g.GameGenres.Any(gg => query.GenreIds.Contains(gg.GenreId)));
        }

        if (query.PlatformIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => g.GamePlatforms.Any(gp => query.PlatformIds.Contains(gp.PlatformId)));
        }

        // Sorting
        gamesQuery = query.SortBy?.ToLowerInvariant() switch
        {
            "most popular" => gamesQuery.OrderByDescending(g => g.Views),
            "most commented" => gamesQuery.OrderByDescending(g => g.Comments.Count),
            "price asc" => gamesQuery.OrderBy(g => g.Price),
            "price desc" => gamesQuery.OrderByDescending(g => g.Price),
            _ => gamesQuery.OrderBy(g => g.Name),
        };

        // Total count before paging
        var totalGames = await gamesQuery.CountAsync(token);

        // Paging
#pragma warning disable S3358 // Ternary operators should not be nested
        var pageSize = query.PageSize.Equals("all", StringComparison.OrdinalIgnoreCase)
            ? totalGames
            : int.TryParse(query.PageSize, out var size) ? size : 10;
#pragma warning restore S3358 // Ternary operators should not be nested

        var totalPages = (int)Math.Ceiling((double)totalGames / pageSize);

        var games = await gamesQuery
            .Skip((query.Page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(token);

        var gameDtos = GameHelper.MapGamesToDtosWithIdAndPublisherId(games);

        return new GamePagedResult
        {
            Games = gameDtos,
            TotalPages = totalPages,
            CurrentPage = query.Page,
        };
    }

    public async Task<IEnumerable<Game>> GetAllGamesAsync(CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetAllGamesAsync)} started");

        var games = await _context.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .Include(g => g.Publisher)
            .Include(g => g.Comments)
            .AsNoTracking()
            .OrderBy(g => g.Key)
            .ToListAsync(token);
        _logger.LogServiceInfo($"{nameof(GetAllGamesAsync)} completed, Retrieved {games.Count} games from repository");

        return games;
    }

    public async Task<Game?> GetGameByIdAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetGameByIdAsync)} started");

        var game = await _context.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .Include(g => g.Publisher)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, token);

        _logger.LogServiceInfo($"{nameof(GetGameByIdAsync)} completed, Retrieved game with ID {id} from repository");

        return game;
    }

    public async Task<Game?> GetGameByKeyAsync(string key, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetGameByKeyAsync)} started");

        var game = await _context.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .Include(g => g.Publisher)
            .Include(g => g.Comments)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => string.Equals(g.Key, key), token);

        _logger.LogServiceInfo($"{nameof(GetGameByKeyAsync)} completed, Retrieved game with key {key} from repository");

        return game;
    }

    public async Task<IEnumerable<Game>> GetGamesByPlatformIdAsync(Guid platformId, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetGamesByPlatformIdAsync)} started");

        var games = await _context.Games
            .Where(g => g.GamePlatforms.Any(gp => gp.PlatformId == platformId))
            .AsNoTracking()
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetGamesByPlatformIdAsync)} completed, Retrieved {games.Count} games from repository");

        return games;
    }

    public async Task<IEnumerable<Game>> GetGamesByGenreIdAsync(Guid genreId, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetGamesByGenreIdAsync)} started");

        var games = await _context.Games
            .Where(g => g.GameGenres.Any(gg => gg.GenreId == genreId))
            .AsNoTracking()
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetGamesByGenreIdAsync)} completed, Retrieved {games.Count} games from repository");

        return games;
    }

    public async Task<Game> CreateGameAsync(Game game, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(CreateGameAsync)} started");

        game.Id = Guid.NewGuid();

        var savedEntity = _context.Games.Add(game);

        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(CreateGameAsync)} completed, Created game with ID {game.Id}");
        return savedEntity.Entity;
    }

    public async Task<Game> UpdateGameAsync(Game game, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(UpdateGameAsync)} started");

        // Fetch the tracked entity
        var existingGame = await FindGameByIdOrThrowAsync(game.Id, token);

        await ClearGamePlatformsAsync(existingGame, token);
        await ClearGameGenresAsync(existingGame, token);

        // Update scalar properties
        _context.Entry(existingGame).CurrentValues.SetValues(game);

        // Update navigation collections (if any)
        SetGamePlatforms(game, existingGame);
        SetGameGenres(game, existingGame);

        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(UpdateGameAsync)} completed, Updated game with ID {game.Id}");

        return existingGame;
    }

    public async Task DeleteGameAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(DeleteGameAsync)} started");

        Game game = await FindGameByIdOrThrowAsync(id, token);

        _context.Games.Remove(game);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(DeleteGameAsync)} completed, Deleted game with ID {id}");
    }

    public async Task<IEnumerable<Genre>> GetGenresByGameKeyAsync(string gameKey, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetGenresByGameKeyAsync)} started");

        var genres = await _context.Games
            .Where(g => string.Equals(g.Key, gameKey))
            .SelectMany(g => g.GameGenres.Select(gg => gg.Genre))
            .Distinct()
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetGenresByGameKeyAsync)} completed, Retrieved {genres.Count} genres for game with key {gameKey}");

        return genres;
    }

    public async Task<IEnumerable<Platform>> GetPlatformsByGameKeyAsync(string gameKey, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPlatformsByGameKeyAsync)} started");

        var platforms = await _context.Games
            .Where(g => string.Equals(g.Key, gameKey))
            .SelectMany(g => g.GamePlatforms.Select(gg => gg.Platform))
            .Distinct()
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetPlatformsByGameKeyAsync)} completed, Retrieved {platforms.Count} platforms for game with key {gameKey}");

        return platforms;
    }

    public async Task<int> GetTotalGamesCountAsync(CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetTotalGamesCountAsync)} started");

        var gamesCount = await _context.Games.CountAsync(token);

        _logger.LogServiceInfo($"{nameof(GetTotalGamesCountAsync)} completed, Total games count is {gamesCount}");

        return gamesCount;
    }

    public async Task<IEnumerable<Game>> GetGamesByPublisherIdAsync(Guid publisherId, CancellationToken token = default)
    {
        var games = await _context.Games
            .AsNoTracking()
            .Where(g => g.PublisherId == publisherId)
            .ToListAsync(token);

        return games;
    }

    public async Task IncrementGameViewsAsync(Game? game, CancellationToken token)
    {
        if (game is not null)
        {
            game.Views++;
            await UpdateGameAsync(game, token);
        }
    }

    private async Task<Game> FindGameByIdOrThrowAsync(Guid id, CancellationToken token)
    {
        return await _context.Games.FindAsync([id], token)
                    ?? throw new KeyNotFoundException($"Game with ID '{id}' was not found.");
    }

    private async Task ClearGamePlatformsAsync(Game game, CancellationToken token)
    {
        var existingPlatforms = await _context.GamePlatforms
                    .Where(gp => gp.GameId == game.Id)
                    .ToListAsync(token);

        _context.GamePlatforms.RemoveRange(existingPlatforms);
    }

    private async Task ClearGameGenresAsync(Game game, CancellationToken token)
    {
        var existingGenres = await _context.GameGenres
                    .Where(gg => gg.GameId == game.Id)
                    .ToListAsync(token);

        _context.GameGenres.RemoveRange(existingGenres);
    }

    private static void SetGameGenres(Game game, Game existingGame)
    {
        existingGame.GameGenres = game.GameGenres;
    }

    private static void SetGamePlatforms(Game game, Game existingGame)
    {
        existingGame.GamePlatforms = game.GamePlatforms;
    }
}
