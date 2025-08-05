using GameStore.Data.DTO;
using GameStore.Data.Entities;

namespace GameStore.Data.Repository.Interfaces;
public interface IGameService
{
    Task<IEnumerable<Game>> GetAllGamesAsync(CancellationToken token = default);

    Task<Game?> GetGameByIdAsync(Guid id, CancellationToken token = default);

    Task<Game?> GetGameByKeyAsync(string key, CancellationToken token = default);

    Task<IEnumerable<Game>> GetGamesByPlatformIdAsync(Guid platformId, CancellationToken token = default);

    Task<IEnumerable<Game>> GetGamesByGenreIdAsync(Guid genreId, CancellationToken token = default);

    Task<Game> CreateGameAsync(Game game, CancellationToken token = default);

    Task<Game> UpdateGameAsync(Game game, CancellationToken token = default);

    Task DeleteGameAsync(Guid id, CancellationToken token = default);

    Task<IEnumerable<Genre>> GetGenresByGameKeyAsync(string gameKey, CancellationToken token = default);

    Task<IEnumerable<Platform>> GetPlatformsByGameKeyAsync(string gameKey, CancellationToken token = default);

    Task<int> GetTotalGamesCountAsync(CancellationToken token = default);

    Task<IEnumerable<Game>> GetGamesByPublisherIdAsync(Guid publisherId, CancellationToken token = default);

    Task IncrementGameViewsAsync(Game? game, CancellationToken token);

    Task<GamePagedResult> GetFilteredGamesAsync(GameFilterQuery query, CancellationToken token);
}
