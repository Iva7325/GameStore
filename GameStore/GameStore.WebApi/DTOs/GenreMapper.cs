using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GenreDTOs;
using GameStore.WebApi.DTOs.Interfaces;

namespace GameStore.WebApi.DTOs;

public class GenreMapper : IGenreMapper
{
    public Genre MapDtoToGenre(GenreDto genreDto)
    {
        var genre = new Genre
        {
            Name = genreDto.Name,
            ParentGenreId = !Guid.TryParse(genreDto.ParentGenreId, out Guid parentGenreId) ? null : parentGenreId,
        };

        return genre;
    }

    public Genre MapDtoOutToGenre(GenreDtoFullProps genreDto)
    {
        var genre = new Genre
        {
            Id = genreDto.Id,
            Name = genreDto.Name,
            ParentGenreId = !Guid.TryParse(genreDto.ParentGenreId, out Guid parentGenreId) ? null : parentGenreId,
        };

        return genre;
    }

    public GenreDto MapGenreToDto(Genre newGenre)
    {
        return new GenreDto
        {
            Name = newGenre.Name,
            ParentGenreId = newGenre.ParentGenreId.ToString(),
        };
    }

    public GenreDtoFullProps MapGenreToDtoOut(Genre newGenre)
    {
        return new GenreDtoFullProps
        {
            Id = newGenre.Id,
            Name = newGenre.Name,
            ParentGenreId = newGenre.ParentGenreId.ToString(),
        };
    }

    public GenreDtoNoParentGenreId MapGenreToDtoNoParentGenreId(Genre newGenre)
    {
        return new GenreDtoNoParentGenreId
        {
            Id = newGenre.Id,
            Name = newGenre.Name,
        };
    }
}
