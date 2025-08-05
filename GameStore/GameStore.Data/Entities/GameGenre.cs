using System.Text.Json.Serialization;

namespace GameStore.Data.Entities;
public class GameGenre
{
    public Guid GameId { get; set; }

    [JsonIgnore]
    public Game Game { get; set; }

    public Guid GenreId { get; set; }

    [JsonIgnore]
    public Genre Genre { get; set; }
}