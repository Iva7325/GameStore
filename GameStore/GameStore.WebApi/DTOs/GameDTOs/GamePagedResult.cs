namespace GameStore.WebApi.DTOs.GameDTOs;

public class GamePagedResult
{
    public List<GameDtoWithIdAndPublisherId> Games { get; set; } =
        [];

    public int TotalPages { get; set; }

    public int CurrentPage { get; set; }
}