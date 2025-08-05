using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class MinPriceFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        if (query.MinPrice.HasValue)
        {
            gamesQuery = gamesQuery.Where(g => g.Price >= query.MinPrice.Value);
        }

        return gamesQuery;
    }
}
