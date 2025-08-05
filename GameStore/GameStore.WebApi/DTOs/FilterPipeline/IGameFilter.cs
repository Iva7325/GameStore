using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;

namespace GameStore.WebApi.DTOs.FilterPipeline;

public interface IGameFilter
{
    IQueryable<Game> Apply(IQueryable<Game> gamesQuery, GameFilterQuery query);
}
