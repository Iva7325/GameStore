using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;

[Route("platforms/{platformId}/games")]
[ApiController]
public class PlatformGamesController(IGameService gameService, IGameMapper gameMapper) : ControllerBase
{
    private readonly IGameService _gameService = gameService;
    private readonly IGameMapper _gameMapper = gameMapper;

    [HttpGet]
    public async Task<IActionResult> GetGamesByPlatformAsync(Guid platformId, CancellationToken token = default)
    {
        var games = await _gameService.GetGamesByPlatformIdAsync(platformId, token);
        return Ok(_gameMapper.MapGamesToDtosWithIdAndPublisherId([.. games]));
    }
}