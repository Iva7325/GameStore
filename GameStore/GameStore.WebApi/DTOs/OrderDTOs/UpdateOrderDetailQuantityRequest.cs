namespace GameStore.WebApi.DTOs.OrderDTOs;

public class UpdateOrderDetailQuantityRequest
{
    public Guid OrderId { get; set; }

    public Guid GameId { get; set; }

    public int NewQuantity { get; set; }
}
