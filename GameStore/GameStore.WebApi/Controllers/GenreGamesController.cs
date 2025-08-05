using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;

[Route("genres/")]
[ApiController]

public class GenreGamesController(IGameService gameService, IGameMapper gameMapper) : ControllerBase
{
    private readonly IGameService _gameService = gameService;
    private readonly IGameMapper _gameMapper = gameMapper;

    [HttpGet("{genreId}/games")]
    public async Task<IActionResult> GetGamesByGenreIdAsync(Guid genreId, CancellationToken token = default)
    {
        var games = await _gameService.GetGamesByGenreIdAsync(genreId, token);
        return Ok(_gameMapper.MapGamesToDtosWithIdAndPublisherId([.. games]));
    }
}
