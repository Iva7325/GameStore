using System.ComponentModel.DataAnnotations;

namespace GameStore.Data.Entities;
public class Publisher
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string CompanyName { get; set; }

    [MaxLength(500)]
    public string? HomePage { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public ICollection<Game> Games { get; set; } =
        [];
}
