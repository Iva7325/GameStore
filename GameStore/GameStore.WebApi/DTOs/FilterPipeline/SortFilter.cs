using System.Globalization;
using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public class SortFilter : IGameFilter
{
    public IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query)
    {
        return query.SortBy?.ToLower(CultureInfo.InvariantCulture) switch
        {
            "most popular" => gamesQuery.OrderByDescending(g => g.Views),
            "most commented" => gamesQuery.OrderByDescending(g => g.Comments.Count),
            "price asc" => gamesQuery.OrderBy(g => g.Price),
            "price desc" => gamesQuery.OrderByDescending(g => g.Price),

            // last option is sort by newest, we don't have a DateTime field in Game entity, so we assume Id is generated in a way that newer games have higher Ids
            "new" => gamesQuery.OrderByDescending(g => g.Id), // Assuming Id is generated in a way that newer games have higher Ids
            _ => gamesQuery,
        };
    }
}
