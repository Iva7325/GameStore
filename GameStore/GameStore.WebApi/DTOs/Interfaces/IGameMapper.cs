using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GameDTOs;
using MongoDB.Bson;

namespace GameStore.WebApi.DTOs.Interfaces;
public interface IGameMapper
{
    List<GameDtoWithIdAndPublisherId> MapGamesToDtosWithIdAndPublisherId(List<Game> games);

    GameDtoWithIdAndPublisherId MapGameToDtoWithIdAndPublisherId(Game game);

    GameDtoWithIdAndPublisherId MapProductToDtoWithIdAndPublisherId(BsonDocument document);

    Game MapRequestWithIdToGame(GameRequestWithId request);

    Game MapRequestToGame(GameRequest request);

    GamePagedResult GetFilteredGames(IEnumerable<Game> gamesQuery, GameFilterQuery query);

    Game MapMongoProductToGame(BsonDocument document);

    string GenerateImageFileName(string gameKey, string contentType);
}