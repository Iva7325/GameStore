namespace GameStore.WebApi.DTOs.GenreDTOs;

public class GenreDto
{
    public string Name { get; set; }

    public string? ParentGenreId { get; set; }
}
