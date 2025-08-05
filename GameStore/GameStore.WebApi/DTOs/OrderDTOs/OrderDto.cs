namespace GameStore.WebApi.DTOs.OrderDTOs;

public class OrderDto
{
    public Guid Id { get; set; }

    public string CustomerId { get; set; }

    public DateTimeOffset? Date { get; set; }
}
