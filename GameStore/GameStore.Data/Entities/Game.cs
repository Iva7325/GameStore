using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameStore.Data.Entities;

public class Game
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; }

    [MaxLength(50)]
    public string Key { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public double Price { get; set; }

    public int UnitInStock { get; set; }

    public int Discount { get; set; }

    public Guid PublisherId { get; set; }

    public int Views { get; set; }

    [JsonIgnore]
    public Publisher Publisher { get; set; }

    public byte[]? Image { get; set; }

    public string? ImageContentType { get; set; }

    public ICollection<GameGenre> GameGenres { get; set; } =
        [];

    public ICollection<GamePlatform> GamePlatforms { get; set; } =
        [];

    public ICollection<Comment> Comments { get; set; } =
        [];
}