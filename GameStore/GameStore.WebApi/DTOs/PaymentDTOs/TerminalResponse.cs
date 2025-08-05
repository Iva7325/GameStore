namespace GameStore.WebApi.DTOs.PaymentDTOs;

public class TerminalResponse
{
    public string AccountNumber { get; set; }

    public string InvoiceNumber { get; set; }

    public int PaymentMethod { get; set; }

    public string AccountId { get; set; }

    public decimal Amount { get; set; }
}
