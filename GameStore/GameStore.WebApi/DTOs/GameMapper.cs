using System.Globalization;
using System.Text.RegularExpressions;
using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.WebApi.DTOs.GameDTOs;
using GameStore.WebApi.DTOs.Interfaces;
using MongoDB.Bson;

namespace GameStore.WebApi.DTOs;

public partial class GameMapper : IGameMapper
{
    public Game MapRequestToGame(GameRequest request)
    {
#pragma warning disable IDE0305 // Simplify collection initialization
        var newGame = new Game
        {
            Name = request.Game.Name,
            Key = request.Game.Key,
            Description = request.Game.Description,
            Price = request.Game.Price,
            UnitInStock = request.Game.UnitInStock,
            Discount = request.Game.Discount,
            PublisherId = request.Publisher,
            GameGenres = request.Genres.Select(genreId => new GameGenre
            {
                GenreId = genreId,
            }).ToList(),
            GamePlatforms = request.Platforms.Select(platformId => new GamePlatform
            {
                PlatformId = platformId,
            }).ToList(),
        };
        newGame.Key = GameHelper.GetOrGenerateKey(newGame);
        var parsed = ParseBase64Image(request.Image);

        if (parsed is not null)
        {
            newGame.Image = parsed.Value.Bytes;
            newGame.ImageContentType = parsed.Value.ContentType;
        }

        return newGame;
    }

    public Game MapRequestWithIdToGame(GameRequestWithId request)
    {
#pragma warning disable IDE0305 // Simplify collection initialization
        var newGame = new Game
        {
            Id = request.Game.Id,
            Name = request.Game.Name,
            Key = request.Game.Key,
            Description = request.Game.Description,
            Price = request.Game.Price,
            UnitInStock = request.Game.UnitInStock,
            Discount = request.Game.Discount,
            PublisherId = request.Publisher,
            GameGenres = request.Genres.Select(genreId => new GameGenre
            {
                GameId = request.Game.Id,
                GenreId = genreId,
            }).ToList(),
            GamePlatforms = request.Platforms.Select(platformId => new GamePlatform
            {
                GameId = request.Game.Id,
                PlatformId = platformId,
            }).ToList(),
        };

        newGame.Key = GameHelper.GetOrGenerateKey(newGame);

        var parsed = ParseBase64Image(request.Image);

        if (parsed is not null)
        {
            newGame.Image = parsed.Value.Bytes;
            newGame.ImageContentType = parsed.Value.ContentType;
        }

        return newGame;
#pragma warning restore IDE0305 // Simplify collection initialization
    }

    public List<GameDtoWithIdAndPublisherId> MapGamesToDtosWithIdAndPublisherId(List<Game> games)
    {
        var gameDtos = games.Select(MapGameToDtoWithIdAndPublisherId).ToList();

        return gameDtos;
    }

    public GameDtoWithIdAndPublisherId MapGameToDtoWithIdAndPublisherId(Game game)
    {
        return new GameDtoWithIdAndPublisherId
        {
            Id = game.Id.ToString(),
            Name = game.Name,
            Key = game.Key,
            Description = game.Description,
            Price = game.Price,
            UnitInStock = game.UnitInStock,
            Discount = game.Discount,
            PublisherId = game.PublisherId,
        };
    }

    public GameDtoWithIdAndPublisherId MapProductToDtoWithIdAndPublisherId(BsonDocument document)
    {
        var id = document.Contains("ProductID") ? document["ProductID"]?.ToString() ?? string.Empty : string.Empty;
        var name = document.Contains("ProductName") ? document["ProductName"]?.ToString() ?? string.Empty : string.Empty;
        var desc = document.Contains("QuantityPerUnit") ? document["QuantityPerUnit"]?.ToString() ?? string.Empty : string.Empty;
        var price = document.Contains("UnitPrice") ? document["UnitPrice"]?.ToDouble() ?? 0.0 : 0.0;
        var unitInStock = document.Contains("UnitsInStock") ? document["UnitsInStock"]?.ToInt32() ?? 0 : 0;
        var discount = document.Contains("Discontinued") ? document["Discontinued"]?.ToInt32() ?? 0 : 0;

        var productDto = new GameDtoWithIdAndPublisherId
        {
            Id = id,
            Name = name,
            Key = name,
            Description = desc,
            Price = price,
            UnitInStock = unitInStock,
            Discount = discount,
            PublisherId = Guid.Empty,
        };

        return productDto;
    }

    public Game MapMongoProductToGame(BsonDocument document)
    {
        string? id = document.Contains("ProductID")
            ? document["ProductID"]?.ToString().PadLeft(32, '0') ?? null : null;
        if (!Guid.TryParse(id, out var gameId))
        {
            gameId = Guid.Empty;
        }

        var name = document.Contains("ProductName") ? document["ProductName"]?.ToString() ?? string.Empty : string.Empty;
        var key = document.Contains("ProductKey") ? document["ProductKey"]?.ToString() ?? string.Empty : string.Empty;
        if (string.IsNullOrWhiteSpace(key))
        {
            key = name;
        }

        var desc = document.Contains("QuantityPerUnit") ? document["QuantityPerUnit"]?.ToString() ?? string.Empty : string.Empty;
        var price = document.Contains("UnitPrice") ? document["UnitPrice"]?.ToDouble() ?? 0.0 : 0.0;
        var unitInStock = document.Contains("UnitsInStock") ? document["UnitsInStock"]?.ToInt32() ?? 0 : 0;
        var discount = document.Contains("Discontinued") ? document["Discontinued"]?.ToInt32() ?? 0 : 0;
        string? pubId = document.Contains("SupplierID")
            ? document["SupplierID"]?.ToString().PadLeft(32, '0') ?? null : null;
        if (!Guid.TryParse(pubId, out var publisherId))
        {
            publisherId = Guid.Empty;
        }

        string? genreId = document.Contains("CategoryID")
            ? document["CategoryID"]?.ToString().PadLeft(32, '0') ?? null : null;

        if (!Guid.TryParse(genreId, out var genreGuid))
        {
            genreGuid = Guid.Empty;
        }

        var game = new Game
        {
            Id = gameId,
            Name = name,
            Key = key,
            Description = desc,
            Price = price,
            UnitInStock = unitInStock,
            Discount = discount,
            PublisherId = publisherId,
            GameGenres =
            [
                new()
                {
                    GameId = gameId,
                    GenreId = genreGuid,
                },
            ],
        };

        return game;
    }

    public GamePagedResult GetFilteredGames(IEnumerable<Game> gamesQuery, GameFilterQuery query)
    {
        if (query.GenreIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => g.GameGenres.Any(genre => query.GenreIds.Contains(genre.GenreId)));
        }

        if (query.PlatformIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => g.GamePlatforms.Any(platform => query.PlatformIds.Contains(platform.PlatformId)));
        }

        if (query.PublisherIds?.Count > 0)
        {
            gamesQuery = gamesQuery.Where(g => query.PublisherIds.Contains(g.PublisherId));
        }

        if (query.MinPrice.HasValue)
        {
            gamesQuery = gamesQuery.Where(g => g.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            gamesQuery = gamesQuery.Where(g => g.Price <= query.MaxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Name) && query.Name.Length >= 3)
        {
            gamesQuery = gamesQuery.Where(g => g.Name.Contains(query.Name));
        }

        gamesQuery = ApplySorting(gamesQuery.AsQueryable(), query.SortBy);

        var totalGames = gamesQuery.Count();

#pragma warning disable S3358 // Ternary operators should not be nested
        var pageSize = query.PageSize.Equals("all", StringComparison.CurrentCultureIgnoreCase)
            ? totalGames : int.TryParse(query.PageSize, out var size) ? size : 10;
#pragma warning restore S3358 // Ternary operators should not be nested

        var totalPages = (int)Math.Ceiling((double)totalGames / pageSize);

        var games = gamesQuery
            .Skip((query.Page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new GamePagedResult
        {
            Games = MapGamesToDtosWithIdAndPublisherId(games),
            TotalPages = totalPages,
            CurrentPage = query.Page,
        };
    }

    public string GenerateImageFileName(string gameKey, string contentType)
    {
        // use image extension from content type, use switch if needed
        string blobName = contentType switch
        {
            "image/png" => $"{gameKey}.png",
            "image/jpeg" or "image/jpg" => $"{gameKey}.jpg",
            "image/gif" => $"{gameKey}.gif",
            _ => $"{gameKey}.bin", // Handle unsupported content types if necessary
        };

        return blobName;
    }

    private static IQueryable<Game> ApplySorting(IQueryable<Game> query, string? sortBy)
    {
        return sortBy?.ToLower(CultureInfo.InvariantCulture) switch
        {
            "most popular" => query.OrderByDescending(g => g.Views),
            "most commented" => query.OrderByDescending(g => g.Comments.Count),
            "price asc" => query.OrderBy(g => g.Price),
            "price desc" => query.OrderByDescending(g => g.Price),

            // last option is sort by newest, we don't have a DateTime field in Game entity, so we assume Id is generated in a way that newer games have higher Ids
            "new" => query.OrderByDescending(g => g.Id), // Assuming Id is generated in a way that newer games have higher Ids
            _ => query,
        };
    }

    private static (byte[] Bytes, string ContentType)? ParseBase64Image(string? base64Image)
    {
        if (string.IsNullOrWhiteSpace(base64Image))
        {
            return null;
        }

        var match = ImageDataRegex().Match(base64Image);

        if (!match.Success)
        {
            return null;
        }

        var contentType = match.Groups["type"].Value;
        var base64Data = match.Groups["data"].Value;
        var bytes = Convert.FromBase64String(base64Data);

        return (bytes, contentType);
    }

    [GeneratedRegex(@"^data:(?<type>.+?);base64,(?<data>.+)$")]
    private static partial Regex ImageDataRegex();
}
