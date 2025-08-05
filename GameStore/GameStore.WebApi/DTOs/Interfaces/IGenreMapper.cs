using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.GenreDTOs;

namespace GameStore.WebApi.DTOs.Interfaces;
public interface IGenreMapper
{
    Genre MapDtoToGenre(GenreDto genreDto);

    Genre MapDtoOutToGenre(GenreDtoFullProps genreDto);

    GenreDto MapGenreToDto(Genre newGenre);

    GenreDtoFullProps MapGenreToDtoOut(Genre newGenre);

    GenreDtoNoParentGenreId MapGenreToDtoNoParentGenreId(Genre newGenre);
}