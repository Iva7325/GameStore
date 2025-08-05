using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class NameFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.Name) && query.Name.Length >= 3)
        {
            gamesQuery = gamesQuery.Where(g => g.Name.Contains(query.Name));
        }

        return gamesQuery;
    }
}
