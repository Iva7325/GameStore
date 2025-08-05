using System.Text.Json.Serialization;

namespace GameStore.Data.Entities;
public class GamePlatform
{
    public Guid GameId { get; set; }

    [JsonIgnore]
    public Game Game { get; set; }

    public Guid PlatformId { get; set; }

    [JsonIgnore]
    public Platform Platform { get; set; }
}