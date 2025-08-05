using GameStore.Data.Entities;

namespace GameStore.Data.Repository.Interfaces;

public interface IGenreService
{
    Task<List<Genre>> GetAllGenreAsync(CancellationToken token = default);

    Task<Genre?> GetGenreByIdAsync(Guid id, CancellationToken token = default);

    Task<Genre> CreateGenreAsync(Genre genre, CancellationToken token = default);

    Task<Genre> UpdateGenreAsync(Genre genre, CancellationToken token = default);

    Task DeleteGenreAsync(Guid id, CancellationToken token = default);

    Task<IEnumerable<Genre>> GetSubGenresByParentIdAsync(Guid parentGenreId, CancellationToken token = default);

    Task<bool> ValidateParentGenreIdAsync(string? parentGenreId, CancellationToken token = default);

    Task<bool> CheckGenreNameExistsAsync(string genreName, CancellationToken token = default);
}
