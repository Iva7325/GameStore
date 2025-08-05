using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.PaymentDTOs;

namespace GameStore.WebApi.Payments;

public interface IPaymentsService
{
    Task<byte[]> GetGeneratedPfdAsync(CancellationToken token = default);

    byte[] GeneratePdfInvoice(Order order);

    Task<TerminalResponseDto> ProcessIboxPaymentAsync(CancellationToken token = default);

    Task<bool> ProcessVisaPaymentsAsync(VisaRequestDto request, CancellationToken token);
}
