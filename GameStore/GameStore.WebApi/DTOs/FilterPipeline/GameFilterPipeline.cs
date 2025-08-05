using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class GameFilterPipeline(IEnumerable<IGameFilter> filters)
{
    private readonly List<IGameFilter> _filters =
        [.. filters];

    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        foreach (var filter in _filters)
        {
            gamesQuery = filter.Apply(gamesQuery, query);
        }

        return gamesQuery;
    }
}
