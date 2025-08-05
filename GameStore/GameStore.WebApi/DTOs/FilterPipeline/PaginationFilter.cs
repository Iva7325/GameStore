using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class PaginationFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        var totalGames = gamesQuery.Count();

#pragma warning disable S3358 // Ternary operators should not be nested
        var pageSize = query.PageSize.Equals("all", StringComparison.CurrentCultureIgnoreCase)
            ? totalGames : int.TryParse(query.PageSize, out var size) ? size : 10;
#pragma warning restore S3358 // Ternary operators should not be nested

        var games = gamesQuery
            .Skip((query.Page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return games.AsQueryable();
    }
}
