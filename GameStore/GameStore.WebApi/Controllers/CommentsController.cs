using GameStore.Data.Helper;
using GameStore.Data.PredefinedValues;
using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.BanDTOs;
using GameStore.WebApi.DTOs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
#pragma warning disable S6960 // Controllers should not have mixed responsibilities
public class CommentsController(ICommentService commentService, IBanService banService) : ControllerBase
#pragma warning restore S6960 // Controllers should not have mixed responsibilities
{
    private readonly ICommentService _commentService = commentService;
    private readonly IBanService _banService = banService;

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCommentsByIdAsync(Guid id, CancellationToken token = default)
    {
        var comments = await _commentService.GetCommentByIdAsync(id, token);
        return Ok(comments);
    }

    [HttpGet("ban/durations")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(List<string>))]
    public IActionResult GetBanDurations()
    {
        var durations = Enum.GetValues<BanDurations>()
                            .Select(d => d.ToDisplayString())
                            .ToList();

        return Ok(durations);
    }

    [HttpPost("ban")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public IActionResult BanUser([FromBody] BanUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.User))
        {
            return BadRequest("User name is required.");
        }

        var duration = _banService.MapRequestStringToBanDuration(request.Duration);

        _banService.BanUser(request.User, duration);
        return Ok();
    }
}
