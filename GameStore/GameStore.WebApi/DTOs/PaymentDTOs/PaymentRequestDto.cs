namespace GameStore.WebApi.DTOs.PaymentDTOs;

public class PaymentRequestDto
{
    public string Method { get; set; }

    public VisaRequestDto? Model { get; set; }
}
