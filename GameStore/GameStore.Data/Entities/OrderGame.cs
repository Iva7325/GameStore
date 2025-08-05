using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GameStore.Data.Entities;

public class OrderGame
{
    [Required]
    public Guid OrderId { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public double Price { get; set; }

    [Required]
    public int Quantity { get; set; }

    public int? Discount { get; set; }

    // Navigation
    [JsonIgnore]
    public Order Order { get; set; }

    public Game Game { get; set; }
}
