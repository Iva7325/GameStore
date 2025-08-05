namespace GameStore.WebApi.DTOs.GameDTOs;

public class GameRequestWithId
{
    public GameDtoWithId Game { get; set; }

    public List<Guid> Genres { get; set; }

    public List<Guid> Platforms { get; set; }

    public Guid Publisher { get; set; }

    public string? Image { get; set; }
}
