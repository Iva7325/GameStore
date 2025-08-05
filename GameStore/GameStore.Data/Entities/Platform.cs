using System.ComponentModel.DataAnnotations;

namespace GameStore.Data.Entities;
public class Platform
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(50)]
    public string Type { get; set; }

    public ICollection<GamePlatform> GamePlatforms { get; set; } =
        [];
}