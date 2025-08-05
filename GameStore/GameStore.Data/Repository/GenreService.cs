using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Repository;

public class GenreService(GameStoreDbContext context, ILogger<GenreService> logger) : IGenreService
{
    private readonly GameStoreDbContext _context = context;
    private readonly ILogger<GenreService> _logger = logger;

    public async Task<List<Genre>> GetAllGenreAsync(CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetAllGenreAsync)} started");

        var genre = await _context.Genres
            .Include(g => g.SubGenres)
            .Include(g => g.ParentGenre)
            .AsNoTracking()
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetAllGenreAsync)} completed, Retrieved {genre.Count} genres from repository");

        return genre;
    }

    public async Task<Genre?> GetGenreByIdAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetGenreByIdAsync)} started");

        var genre = await _context.Genres
            .Include(g => g.SubGenres)
            .Include(g => g.ParentGenre)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, token);

        _logger.LogServiceInfo($"{nameof(GetGenreByIdAsync)} completed, Retrieved genre with ID {id} from repository");

        return genre;
    }

    public async Task<Genre> CreateGenreAsync(Genre genre, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(CreateGenreAsync)} started");

        genre.Id = Guid.NewGuid();
        _context.Genres.Add(genre);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(CreateGenreAsync)} completed, Created genre with ID {genre.Id}");

        return genre;
    }

    public async Task<Genre> UpdateGenreAsync(Genre genre, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(UpdateGenreAsync)} started");

        Genre existingGenre = await FindGenreByIdAsync(genre, token);

        UpdateGenreProperties(existingGenre, genre);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"{nameof(UpdateGenreAsync)} completed, Updated genre with ID {genre.Id}");

        return existingGenre;
    }

    public async Task DeleteGenreAsync(Guid id, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(DeleteGenreAsync)} started");

        var existingGenre = await _context.Genres.FindAsync([id], token)
            ?? throw new KeyNotFoundException($"Genre with ID '{id}' was not found.");

        _context.Genres.Remove(existingGenre);

        _logger.LogServiceInfo($"{nameof(DeleteGenreAsync)} completed, Deleted genre with ID {id}");

        await _context.SaveChangesAsync(token);
    }

    public async Task<IEnumerable<Genre>> GetSubGenresByParentIdAsync(Guid parentGenreId, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetSubGenresByParentIdAsync)} started");

        var subGenres = await _context.Genres
            .Where(g => g.ParentGenreId == parentGenreId)
            .ToListAsync(token);

        _logger.LogServiceInfo($"{nameof(GetSubGenresByParentIdAsync)} completed, Retrieved {subGenres.Count} sub-genres from repository");

        return subGenres;
    }

    public async Task<bool> ValidateParentGenreIdAsync(string? parentGenreId, CancellationToken token = default)
    {
        return Guid.TryParse(parentGenreId, out var parsedGuid) && parsedGuid != Guid.Empty && await _context.Genres
            .AsNoTracking()
            .AnyAsync(g => g.Id == parsedGuid, token);
    }

    public async Task<bool> CheckGenreNameExistsAsync(string genreName, CancellationToken token = default)
    {
        return await GetAllGenreAsync(token) is var allGenres &&
            allGenres.Any(g => string.Equals(g.Name, genreName, StringComparison.OrdinalIgnoreCase));
    }

    private async Task<Genre> FindGenreByIdAsync(Genre genre, CancellationToken token)
    {
        return await _context.Genres.FindAsync([genre.Id], token)
                    ?? throw new KeyNotFoundException($"Genre with ID '{genre.Id}' was not found.");
    }

    private static void UpdateGenreProperties(Genre target, Genre source)
    {
        target.Name = source.Name;
        target.ParentGenreId = source.ParentGenreId;
        target.ParentGenre = source.ParentGenre;
    }
}
