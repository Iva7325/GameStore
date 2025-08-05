namespace GameStore.WebApi.DTOs.PaymentDTOs;

public class TerminalResponseDto
{
    public Guid UserId { get; set; }

    public Guid OrderId { get; set; }

    public DateTimeOffset PaymentDate { get; set; }

    public decimal Sum { get; set; }
}
