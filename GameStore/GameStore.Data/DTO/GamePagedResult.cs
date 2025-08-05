namespace GameStore.Data.DTO;

public class GamePagedResult
{
    public List<GameDtoWithIdAndPublisherId> Games { get; set; } =
        [];

    public int TotalPages { get; set; }

    public int CurrentPage { get; set; }
}