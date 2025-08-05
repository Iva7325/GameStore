using GameStore.Data.Entities;
using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.PlatformDTOs;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class PlatformsController(IPlatformService platformService, IPlatformMapper platformMapper) : ControllerBase
{
    private readonly IPlatformService _platformService = platformService;
    private readonly IPlatformMapper _platformMapper = platformMapper;

    [HttpGet]
    public async Task<IActionResult> GetAllPlatformsAsync(CancellationToken token = default)
    {
        var platforms = await _platformService.GetPlatformAllAsync(token);

        List<PlatformDtoWithId> platformDtos =
            [.. platforms.Select(_platformMapper.MapPlatformToDtoWithId)];

        return Ok(platformDtos);
    }

    [HttpPost]
    public async Task<IActionResult> AddPlatformAsync([FromBody] PlatformRequest request, CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(request.Platform.Type))
        {
            return BadRequest("Platform type cannot be empty.");
        }

        if (await _platformService.PlatformTypeExistsAsync(request.Platform.Type, token))
        {
            return Conflict($"Platform with type '{request.Platform.Type}' already exists.");
        }

        Platform newPlatform = _platformMapper.MapRequestToPlatform(request);

        var savedPlatform = await _platformService.CreatePlatformAsync(newPlatform, token);

        return CreatedAtAction(
            "GetPlatformById",
            new { id = savedPlatform.Id },
            _platformMapper.MapPlatformToDtoWithId(savedPlatform));
    }

    [HttpGet("{id}", Name = "GetPlatformById")]
    public async Task<IActionResult> GetPlatformByIdAsync(Guid id, CancellationToken token = default)
    {
        var platform = await _platformService.GetPlatformByIdAsync(id, token);
        return platform == null ?
            NotFound($"Platform with ID {id} not found.") : Ok(_platformMapper.MapPlatformToDtoWithId(platform));
    }

    [HttpPut]
    public async Task<IActionResult> UpdatePlatformAsync([FromBody] PlatformRequestWithId request, CancellationToken token = default)
    {
        var existingPlatform = await _platformService.GetPlatformByIdAsync(request.Platform.Id, token);

        if (existingPlatform is null)
        {
            return NotFound($"Platform with ID '{request.Platform.Id}' was not found.");
        }

        if (await _platformService.PlatformTypeExistsAsync(request.Platform.Type, token))
        {
            return Conflict($"Platform with type '{request.Platform.Type}' already exists.");
        }

        existingPlatform.Type = request.Platform.Type;
        await _platformService.UpdatePlatformAsync(existingPlatform, token);

        return Ok(_platformMapper.MapPlatformToDtoWithId(existingPlatform));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlatformAsync(Guid id, CancellationToken token = default)
    {
        var platform = await _platformService.GetPlatformByIdAsync(id, token);

        if (platform is null)
        {
            return NotFound($"Platform with ID '{id}' was not found.");
        }

        await _platformService.DeletePlatformAsync(id, token);
        return NoContent();
    }
}
