using System.ComponentModel.DataAnnotations;
using GameStore.Data.PredefinedValues;

namespace GameStore.Data.Entities;

public class Order
{
    [Key]
    public Guid Id { get; set; }

    public DateTime? Date { get; set; }

    [Required]
    public Guid CustomerId { get; set; }

    [Required]
    public OrderStatus Status { get; set; }

    public ICollection<OrderGame> OrderGames { get; set; } =
        [];

    // MongoDb Fields
    public int? EmployeeId { get; set; }

    public DateTime? RequiredDate { get; set; }

    public DateTime? ShippedDate { get; set; }

    public int? ShipVia { get; set; }

    public double? Freight { get; set; }

    [MaxLength(50)]
    public string? ShipName { get; set; }

    [MaxLength(50)]
    public string? ShipAddress { get; set; }

    [MaxLength(50)]
    public string? ShipCity { get; set; }

    [MaxLength(50)]
    public string? ShipRegion { get; set; }

    [MaxLength(20)]
    public string? ShipPostalCode { get; set; }

    [MaxLength(50)]
    public string? ShipCountry { get; set; }
}
