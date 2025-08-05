using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class MaxPriceFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        if (query.MaxPrice.HasValue)
        {
            gamesQuery = gamesQuery.Where(g => g.Price <= query.MaxPrice.Value);
        }

        return gamesQuery;
    }
}
