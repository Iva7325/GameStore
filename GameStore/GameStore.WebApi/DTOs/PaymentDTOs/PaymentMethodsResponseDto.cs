namespace GameStore.WebApi.DTOs.PaymentDTOs;

public class PaymentMethodsResponseDto
{
    public IEnumerable<PaymentMethodDto> PaymentMethods { get; set; }
}
