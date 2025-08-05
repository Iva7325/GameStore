namespace GameStore.WebApi.DTOs.GenreDTOs;

public class GenreDtoFullProps
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string? ParentGenreId { get; set; }
}
