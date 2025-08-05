using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class PlatformFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        if (query.PlatformIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => g.GamePlatforms.Any(platform => query.PlatformIds.Contains(platform.PlatformId)));
        }

        return gamesQuery;
    }
}
