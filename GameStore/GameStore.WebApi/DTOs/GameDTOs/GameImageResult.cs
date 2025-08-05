namespace GameStore.WebApi.DTOs.GameDTOs;

public class GameImageResult
{
    public byte[] ImageData { get; set; } = default!;

    public string? ContentType { get; set; }
}