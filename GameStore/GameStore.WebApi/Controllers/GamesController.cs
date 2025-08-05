using GameStore.Data.AzureBlob;
using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.MongoDb.Services;
using GameStore.Data.PredefinedValues;
using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs;
using GameStore.WebApi.DTOs.CommentDTOs;
using GameStore.WebApi.DTOs.FilterPipeline;
using GameStore.WebApi.DTOs.GameDTOs;
using GameStore.WebApi.DTOs.GenreDTOs;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.PlatformDTOs;
using GameStore.WebApi.DTOs.PublisherDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class GamesController(
    IGameService gameService,
    ICommentService commentService,
    MongoProductRepository mongoProductRepository,
    MappingService mappingService,
    ChangeLogRepository changeLogRepository,
    GameFilterPipeline pipeline) : ControllerBase
{
    private readonly IGameService _gameService = gameService;
    private readonly IGameMapper _gameMapper = mappingService.GameMapper;
    private readonly IGenreMapper _genreMapper = mappingService.GenreMapper;
    private readonly IPlatformMapper _platformMapper = mappingService.PlatformMapper;
    private readonly IPublisherMapper _publisherMapper = mappingService.PublisherMapper;
    private readonly ICommentService _commentService = commentService;
    private readonly MongoProductRepository _mongoProductRepository = mongoProductRepository;
    private readonly ChangeLogRepository _changeLogRepository = changeLogRepository;
    private readonly ICommentMapper _commentMapper = mappingService.CommentMapper;
    private readonly GameFilterPipeline _pipeline = pipeline;
    private readonly IBlobStorageService _blobStorageService = mappingService.BlobStorageService;
    private readonly IMemoryCache _memoryCache = mappingService.Cache;

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CreateGameAsync([FromBody] GameRequest request, CancellationToken token = default)
    {
        return await CreateGameHelperAsync(request, token);
    }

    [HttpGet]
    public async Task<IActionResult> GetFilteredGamesQueryAsync(
        [FromQuery] GameFilterQueryRequest request,
        CancellationToken token = default)
    {
        var query = new Data.DTO.GameFilterQuery
        {
            GenreIds = request.Genres,
            PlatformIds = request.Platforms,
            PublisherIds = request.Publishers,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            PublishDateFilter = request.DatePublishing,
            Name = request.Name,
            SortBy = request.Sort,
            Page = request.Page ?? 1,
            PageSize = request.PageCount?.ToString() ?? "20",
            Trigger = request.Trigger,
        };

        // 🔥 This method should now return a filtered + paginated result
        var pagedResult = await _gameService.GetFilteredGamesAsync(query, token);

        return Ok(new
        {
            games = pagedResult.Games,
            totalPages = pagedResult.TotalPages,
            currentPage = pagedResult.CurrentPage,
        });
    }

    [HttpGet("old-filtered")]
    public async Task<IActionResult> GetFilteredGamesAsync(
        [FromQuery] GameFilterQueryRequest request,
        CancellationToken token = default)
    {
        // we don't have PublishDate field in Game entity
        var query = new GameFilterQuery
        {
            GenreIds = request.Genres,
            PlatformIds = request.Platforms,
            PublisherIds = request.Publishers,
            MinPrice = request.MinPrice,
            MaxPrice = request.MaxPrice,
            PublishDateFilter = request.DatePublishing,
            Name = request.Name,
            SortBy = request.Sort,
            Page = request.Page ?? 1,
            PageSize = request.PageCount?.ToString() ?? "all",
            Trigger = request.Trigger,
        };
        var gg = await _gameService.GetAllGamesAsync(token);

        var games = gg.ToList();

        var mongoDocuments = await _mongoProductRepository.GetAllProducts(token);

        var mappedMongoDocuments = mongoDocuments
            .Select(_gameMapper.MapMongoProductToGame)
            .Where(doc => games.FirstOrDefault(g => g.Name == doc.Name) is null)
            .ToList();

        games.AddRange(mappedMongoDocuments);

        var pagedResult = _gameMapper.GetFilteredGames(games, query);

        // start of Pipeline filtering
        var pipelineResult = _pipeline.Apply(games.AsQueryable(), query);

        var totalGames = pipelineResult.Count();
#pragma warning disable S3358 // Ternary operators should not be nested
        var pageSize = query.PageSize.Equals("all", StringComparison.CurrentCultureIgnoreCase)
            ? totalGames : int.TryParse(query.PageSize, out var size) ? size : 10;
#pragma warning restore S3358 // Ternary operators should not be nested

        var totalPages = (int)Math.Ceiling((double)totalGames / pageSize);

        var pagedGames = new GamePagedResult
        {
            Games = _gameMapper.MapGamesToDtosWithIdAndPublisherId([.. pipelineResult]),
            TotalPages = totalPages,
            CurrentPage = query.Page,
        };

        // end of Pipeline filtering
        Console.WriteLine(pagedGames);

        return Ok(new
        {
            games = pagedResult.Games,
            totalPages = pagedResult.TotalPages,
            currentPage = pagedResult.CurrentPage,
        });
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAllGamesAsync(CancellationToken token = default)
    {
        var games = await _gameService.GetAllGamesAsync(token);
        List<GameDtoWithIdAndPublisherId> gameDtos = _gameMapper.MapGamesToDtosWithIdAndPublisherId([.. games]);

        return Ok(gameDtos);
    }

    [HttpGet("{key}")]
    public async Task<IActionResult> GetGameByKeyAsync(string key, CancellationToken token = default)
    {
        var game = await _gameService.GetGameByKeyAsync(key, token);

        var product = await _mongoProductRepository.GetProductByName(key, token);

        if (game is null && product is null)
        {
            return NotFound($"Game with key '{key}' was not found.");
        }

        if (game is null && product is not null)
        {
            MongoDbStatus.IsFromMongoDb = true;
            game = _gameMapper.MapMongoProductToGame(product);
        }
        else
        {
            MongoDbStatus.IsFromMongoDb = false;
            game.UnitInStock += await _mongoProductRepository.GetProductCountByName(game.Name, token);
            await _gameService.IncrementGameViewsAsync(game, token);
        }

        return Ok(_gameMapper.MapGameToDtoWithIdAndPublisherId(game));
    }

    [HttpGet("find/{id}", Name = "GetGameById")]
    public async Task<IActionResult> GetGameByIdAsync(string id, CancellationToken token = default)
    {
        return string.IsNullOrWhiteSpace(id)
            ? BadRequest("ID cannot be null or empty.")
            : id switch
            {
                _ when Guid.TryParse(id, out var guid) => await HandleGuidIdAsync(guid, id, token),
                _ when int.TryParse(id, out var intId) => await HandleIntIdAsync(intId, id, token),
                _ => BadRequest("ID format is invalid."),
            };
    }

    [HttpPut]
    public async Task<IActionResult> UpdateGameAsync([FromBody] GameRequestWithId request, CancellationToken token = default)
    {
        if (!MongoDbStatus.IsFromMongoDb)
        {
            var existingGame = await _gameService.GetGameByIdAsync(request.Game.Id, token);

            if (existingGame is null)
            {
                return NotFound($"Game with ID '{request.Game.Id}' was not found.");
            }

            var views = existingGame.Views; // Assuming you want to keep the views count unchanged

            existingGame = _gameMapper.MapRequestWithIdToGame(request);

            existingGame.Views = views; // Restore the views count

            await BlobUploadGameImage(existingGame, token);

            var updatedGame = await _gameService.UpdateGameAsync(existingGame, token);

            await _changeLogRepository.LogChangeAsync(
                action: "Update",
                entityType: nameof(Game),
                oldVersion: existingGame,
                newVersion: updatedGame,
                token);

            return Ok(_gameMapper.MapGameToDtoWithIdAndPublisherId(updatedGame));
        }

        GameRequest requestWithoutId = new()
        {
            Game = new GameDto
            {
                Name = request.Game.Name,
                Key = string.Empty,
                Description = request.Game.Description,
                Price = request.Game.Price,
                UnitInStock = request.Game.UnitInStock,
                Discount = request.Game.Discount,
            },
            Publisher = request.Publisher,
            Genres = request.Genres,
            Platforms = request.Platforms,
        };

        return await CreateGameHelperAsync(requestWithoutId, token);
    }

    [HttpDelete("{key}")]
    public async Task<IActionResult> DeleteGameAsync(string key, CancellationToken token = default)
    {
        var existingGame = await _gameService.GetGameByKeyAsync(key, token);

        if (existingGame == null)
        {
            return NotFound($"Game with Key: '{key}' was not found.");
        }

        await _gameService.DeleteGameAsync(existingGame.Id, token);

        await _changeLogRepository.LogChangeAsync(
                action: "Delete",
                entityType: nameof(Game),
                oldVersion: existingGame,
                newVersion: null,
                token);

        return NoContent();
    }

    [HttpGet("{key}/file")]
    public async Task<IActionResult> DownloadGameFileAsync(string key, CancellationToken token)
    {
        if (MongoDbStatus.IsFromMongoDb)
        {
            return Ok();
        }

        var game = await _gameService.GetGameByKeyAsync(key, token);

        if (game == null)
        {
            return NotFound($"Game with key '{key}' was not found.");
        }

        // Generate the file
        var filePath = GameHelper.GenerateGameFile(game); // Assuming this is your helper class

        if (!System.IO.File.Exists(filePath))
        {
            return NotFound("Generated game file not found.");
        }

        var memory = new MemoryStream();
        await using (var stream = new FileStream(
            filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.DeleteOnClose))
        {
            await stream.CopyToAsync(memory, token);
        }

        memory.Position = 0;
        var contentType = "text/plain"; // Since it's a .txt file
        var fileName = Path.GetFileName(filePath);

        return File(memory, contentType, fileName);
    }

    [HttpGet("{key}/genres")]
    public async Task<IActionResult> GetGenresByGameKeyAsync(string key, CancellationToken token)
    {
        List<GenreDtoNoParentGenreId> genreDtosOutNoParentGenreId =
            [];
        if (!MongoDbStatus.IsFromMongoDb)
        {
            var genres = await _gameService.GetGenresByGameKeyAsync(key, token);

            if (!genres.Any())
            {
                return NotFound($"No genres found by game key: {key}");
            }

            genreDtosOutNoParentGenreId =
                [.. genres.Select(_genreMapper.MapGenreToDtoNoParentGenreId)];
        }

        return Ok(genreDtosOutNoParentGenreId);
    }

    [HttpGet("{key}/platforms")]
    public async Task<IActionResult> GetPlatformsByGameKeyAsync(string key, CancellationToken token)
    {
        List<PlatformDtoWithId> platformDtoWithIds =
            [];
        if (!MongoDbStatus.IsFromMongoDb)
        {
            var platforms = await _gameService.GetPlatformsByGameKeyAsync(key, token);

            if (!platforms.Any())
            {
                return NotFound($"No platforms found by game key: {key}");
            }

            platformDtoWithIds =
                [.. platforms.Select(_platformMapper.MapPlatformToDtoWithId)];
        }

        return Ok(platformDtoWithIds);
    }

    [HttpGet("{key}/publisher")]
    public async Task<IActionResult> GetPublisherByGameKeyAsync(string key, CancellationToken token)
    {
        var publisherDto = new PublisherDtoWithId();

        if (!MongoDbStatus.IsFromMongoDb)
        {
            var game = await _gameService.GetGameByKeyAsync(key, token);
            if (game == null)
            {
                return NotFound($"Game with key '{key}' was not found.");
            }

            publisherDto = _publisherMapper.MapPublisherToDtoWithId(game.Publisher);
        }

        return Ok(publisherDto);
    }

    [HttpPost("{key}/comments")]
    public async Task<IActionResult> AddCommentToGameAsync(string? key, [FromBody] CommentRequest request, CancellationToken token)
    {
        if (MongoDbStatus.IsFromMongoDb)
        {
            return Ok();
        }

        if (string.IsNullOrWhiteSpace(request.Comment.Id))
        {
            request.Comment.Id = User.Identity?.Name ?? "Guest";
        }

        if (string.IsNullOrWhiteSpace(request.Comment.Body))
        {
            return BadRequest("Comment body is required.");
        }

        var game = await _gameService.GetGameByKeyAsync(key!, token);

        if (game == null)
        {
            return NotFound($"Game with key '{key}' was not found.");
        }

        var newComment = _commentMapper.MapRequestToComment(game, request);

        _ = await _commentService.CreateNewCommentAsync(newComment, token);

        return Ok();
    }

    [HttpGet("{key}/comments")]
    public async Task<IActionResult> GetCommentsByGameKeyAsync(string key, CancellationToken token = default)
    {
        if (MongoDbStatus.IsFromMongoDb)
        {
            List<CommentResponseDtoWithId> noComments =
                [];
            return Ok(noComments);
        }

        var game = await _gameService.GetGameByKeyAsync(key, token);

        if (game is null)
        {
            return NotFound($"Game with key '{key}' not found.");
        }

        var comments = game.Comments;

        var commentDict = comments.ToDictionary(c => c.Id, c => new CommentResponseDtoWithId
        {
            Id = c.Id,
            Name = c.Name,
            Body = c.Body,
        });

        foreach (var comment in comments)
        {
            if (comment.ParentCommentId.HasValue &&
                commentDict.TryGetValue(comment.ParentCommentId.Value, out var parentDto))
            {
                parentDto.ChildComments.Add(commentDict[comment.Id]);
            }
        }

        var topLevel = comments
            .Where(c => c.ParentCommentId == null)
            .Select(c => commentDict[c.Id])
            .ToList();

        return Ok(topLevel);
    }

    [HttpDelete("{key}/comments/{id}")]
    public async Task<IActionResult> DeleteCommentAsync(string key, Guid id, CancellationToken token = default)
    {
        var game = await _gameService.GetGameByKeyAsync(key, token);
        if (game == null)
        {
            return NotFound($"Game with key '{key}' not found.");
        }

        await _commentService.DeleteCommentOrQuoteAsync(game.Id, id, token);

        Console.WriteLine($"{key}, {id}");
        return Ok();
    }

    [HttpGet("pagination-options")]
    public ActionResult<IEnumerable<string>> GetPaginationOptions()
    {
        return Ok(PaginationDefaults.Options);
    }

    [HttpGet("sorting-options")]
    public ActionResult<IEnumerable<string>> GetSortingOptions()
    {
        return Ok(SortingDefaults.Options.Values);
    }

    [HttpGet("publish-date-options")]
    public ActionResult<IEnumerable<string>> GetPublishDateOptions()
    {
        return Ok(PublishDateFilterDefaults.Options.Values);
    }

    [HttpGet("{key}/image")]
    public async Task<IActionResult> GetGameImageAsync(string key, CancellationToken token = default)
    {
        var game = await _gameService.GetGameByKeyAsync(key, token);

        GameImageResult? gameImage;

        if (game is null || game.Image is null)
        {
            gameImage = new GameImageResult
            {
                ImageData =
                [],
                ContentType = "application/octet-stream",
            };

            return File(gameImage.ImageData, gameImage.ContentType, $"{game.Key}.bin");
        }

        gameImage = new GameImageResult
        {
            ImageData = game.Image,
            ContentType = game.ImageContentType ?? "application/octet-stream",
        };

        var extension = game.ImageContentType switch
        {
            "image/jpeg" => ".jpg",
            "image/jpg" => ".jpg",
            "image/png" => ".png",
            "image/gif" => ".gif",
            _ => ".bin",
        };

        var fileName = $"{game.Key}{extension}";
        var cacheKey = $"game-image-{fileName}";

        // Try to retrieve from cache
        if (_memoryCache.TryGetValue(cacheKey, out byte[] cachedImage))
        {
            return File(cachedImage!, gameImage.ContentType, fileName);
        }

        var blobStream = await _blobStorageService.DownloadAsync($"{fileName}", token);

        await using var memoryStream = new MemoryStream();
        await blobStream.CopyToAsync(memoryStream, token);
        var imageBytes = memoryStream.ToArray();

        _memoryCache.Set(cacheKey, imageBytes, TimeSpan.FromMinutes(10));

        return File(imageBytes, gameImage.ContentType, $"{fileName}");
    }

    private async Task<IActionResult> HandleGuidIdAsync(Guid guid, string originalId, CancellationToken token)
    {
        var game = await _gameService.GetGameByIdAsync(guid, token);

        if (game is null)
        {
            return NotFound($"Game with ID '{originalId}' was not found.");
        }

        game.UnitInStock += await _mongoProductRepository.GetProductCountByName(game.Name, token);
        await _gameService.IncrementGameViewsAsync(game, token);

        return Ok(_gameMapper.MapGameToDtoWithIdAndPublisherId(game));
    }

    private async Task<IActionResult> HandleIntIdAsync(int intId, string originalId, CancellationToken token)
    {
        var product = await _mongoProductRepository.GetProductById(intId, token);
        return product is null
            ? NotFound($"Product with ID '{originalId}' was not found.")
            : Ok(_gameMapper.MapProductToDtoWithIdAndPublisherId(product));
    }

    private async Task<IActionResult> CreateGameHelperAsync(GameRequest request, CancellationToken token)
    {
        Game newGame = _gameMapper.MapRequestToGame(request);
        await BlobUploadGameImage(newGame, token);

        var savedGame = await _gameService.CreateGameAsync(newGame, token);

        await _changeLogRepository.LogChangeAsync(
                action: "Create",
                entityType: nameof(Game),
                oldVersion: null,
                newVersion: savedGame,
                token);

        MongoDbStatus.IsFromMongoDb = false;

        return CreatedAtAction(
            "GetGameById",
            new { id = savedGame.Id },
            _gameMapper.MapGameToDtoWithIdAndPublisherId(newGame));
    }

    private async Task<string> BlobUploadGameImage(Game newGame, CancellationToken token)
    {
        if (newGame.Image is not null && !string.IsNullOrWhiteSpace(newGame.ImageContentType))
        {
            string blobName = _gameMapper.GenerateImageFileName(newGame.Key, newGame.ImageContentType);

            using var imageStream = new MemoryStream(newGame.Image);

            var uri = await _blobStorageService.UploadAsync(blobName, imageStream, newGame.ImageContentType, token);

            return uri;
        }

        return string.Empty;
    }
}
