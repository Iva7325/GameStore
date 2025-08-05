using GameStore.Data.Entities;
using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.GenreDTOs;
using GameStore.WebApi.DTOs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
public class GenresController(IGenreService genreService, IGenreMapper genreMapper) : ControllerBase
{
    private readonly IGenreService _genreService = genreService;
    private readonly IGenreMapper _genreMapper = genreMapper;

    [HttpPost]
    public async Task<IActionResult> AddGenreAsync([FromBody] GenreRequest request, CancellationToken token)
    {
        var genreDto = request.Genre;

        if (string.IsNullOrWhiteSpace(genreDto.Name))
        {
            return BadRequest("Genre name cannot be empty.");
        }

        if (!string.IsNullOrWhiteSpace(genreDto.ParentGenreId) &&
            !await _genreService.ValidateParentGenreIdAsync(genreDto.ParentGenreId, token))
        {
            return NotFound($"Parent genre with ID '{genreDto.ParentGenreId}' was not found.");
        }

        if (await _genreService.CheckGenreNameExistsAsync(genreDto.Name, token))
        {
            return Conflict($"Genre with name '{genreDto.Name}' already exists.");
        }

        Genre newGenre = _genreMapper.MapDtoToGenre(genreDto);

        var savedGenre = await _genreService.CreateGenreAsync(newGenre, token);

        return CreatedAtAction(
            "GetGenreById", new { id = savedGenre.Id }, _genreMapper.MapGenreToDtoOut(savedGenre));
    }

    [HttpGet("{id}", Name = "GetGenreById")]
    public async Task<IActionResult> GetGenreByIdAsync(Guid id, CancellationToken token)
    {
        var genre = await _genreService.GetGenreByIdAsync(id, token);

        return genre == null ? NotFound() : Ok(_genreMapper.MapGenreToDtoOut(genre));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllGenresAsync(CancellationToken token)
    {
        var genres = await _genreService.GetAllGenreAsync(token);

        List<GenreDtoNoParentGenreId> genreDtosOutNoParentGenreId =
            [.. genres.Select(_genreMapper.MapGenreToDtoNoParentGenreId)];

        return Ok(genreDtosOutNoParentGenreId);
    }

    [HttpGet("{id}/genres")]
    public async Task<IActionResult> GetSubGenresByParentIdAsync(Guid id, CancellationToken token)
    {
        var subGenres = await _genreService.GetSubGenresByParentIdAsync(id, token);

        List<GenreDtoNoParentGenreId> genreDtosOutNoParentGenreId =
            [.. subGenres.Select(_genreMapper.MapGenreToDtoNoParentGenreId)];

        return Ok(genreDtosOutNoParentGenreId);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateGenreAsync([FromBody] GenreRequestFullProps request, CancellationToken token)
    {
        var existingGenre = await _genreService.GetGenreByIdAsync(request.Genre.Id, token);

        if (existingGenre is null)
        {
            return NotFound($"Genre with ID {request.Genre.Id} not found.");
        }

        if (!string.IsNullOrWhiteSpace(request.Genre.ParentGenreId) &&
            !await _genreService.ValidateParentGenreIdAsync(request.Genre.ParentGenreId, token))
        {
            return NotFound($"Parent genre with ID '{request.Genre.ParentGenreId}' was not found.");
        }

        if (!string.Equals(existingGenre.Name, request.Genre.Name, StringComparison.OrdinalIgnoreCase) &&
            await _genreService.CheckGenreNameExistsAsync(request.Genre.Name, token))
        {
            return Conflict($"Genre with name '{request.Genre.Name}' already exists.");
        }

        var updated = await _genreService.UpdateGenreAsync(_genreMapper.MapDtoOutToGenre(request.Genre), token);

        return Ok(_genreMapper.MapGenreToDtoOut(updated));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenreAsync(Guid id, CancellationToken token)
    {
        var existingGenre = await _genreService.GetGenreByIdAsync(id, token);

        if (existingGenre is null)
        {
            return NotFound($"Genre with ID {id} not found.");
        }

        await _genreService.DeleteGenreAsync(id, token);
        return NoContent();
    }
}
