using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class GenreFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        if (query.GenreIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => g.GameGenres.Any(genre => query.GenreIds.Contains(genre.GenreId)));
        }

        return gamesQuery;
    }
}