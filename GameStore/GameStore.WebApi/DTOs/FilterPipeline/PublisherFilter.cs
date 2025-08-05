using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class PublisherFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        if (query.PublisherIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => query.PublisherIds.Contains(g.PublisherId));
        }

        return gamesQuery;
    }
}
