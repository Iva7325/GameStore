using GameStore.Data.Entities;
using GameStore.Data.PredefinedValues;
using GameStore.Data.Repository;
using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.PaymentDTOs;
using Microsoft.Extensions.Options;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;

namespace GameStore.WebApi.Payments;

public class PaymentsService(
    IOptions<InvoiceSettings> settings,
    IEnumerable<IOrderService> orderServices,
    HttpClient httpClient,
    IConfiguration configuration) : IPaymentsService
{
    private readonly InvoiceSettings _settings = settings.Value;
    private readonly IOrderService _orderService = orderServices.First(service => service is OrderService);
    private readonly HttpClient _httpClient = httpClient;
    private readonly IConfiguration _configuration = configuration;

    public async Task<byte[]> GetGeneratedPfdAsync(CancellationToken token = default)
    {
        var order = await _orderService.GetOpenOrderAsync<Order>(token: token);

        if (order == null || order.OrderGames.Count == 0)
        {
            throw new InvalidOperationException("No open order found or the order is empty.");
        }

        var invoiceBytes = GeneratePdfInvoice(order); // Generate PDF

        await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Checkout, token); // Update order status to Paid

        return invoiceBytes;
    }

    public byte[] GeneratePdfInvoice(Order order)
    {
        using var stream = new MemoryStream();
        var document = new PdfDocument();
        var page = document.AddPage();
        var gfx = XGraphics.FromPdfPage(page);
        var font = new XFont("Verdana", 12, XFontStyle.Regular);

        var userId = order.CustomerId.ToString();
        var orderId = order.Id.ToString();
        var creationDate = DateTime.UtcNow;
        var validityDate = creationDate.AddDays(_settings.ValidityDays);
        var totalSum = order.OrderGames.Sum(og => (og.Price - og.Discount) * og.Quantity);

        int y = 40 + 20;
        gfx.DrawString($"User ID: {userId}", font, XBrushes.Black, new XPoint(20, y));
        y += 20;
        gfx.DrawString($"Order ID: {orderId}", font, XBrushes.Black, new XPoint(20, y));
        y += 20;
        gfx.DrawString($"Creation Date: {creationDate:yyyy-MM-dd}", font, XBrushes.Black, new XPoint(20, y));
        y += 20;
        gfx.DrawString($"Valid Until: {validityDate:yyyy-MM-dd}", font, XBrushes.Black, new XPoint(20, y));
        y += 20;
        gfx.DrawString($"Total Sum: {totalSum:C}", font, XBrushes.Black, new XPoint(20, y));

        document.Save(stream);
        return stream.ToArray();
    }

    public async Task<TerminalResponseDto> ProcessIboxPaymentAsync(CancellationToken token = default)
    {
        var paymentUrl = _configuration["IBOXSettings:IBOXUrl"] ?? throw new InvalidOperationException("IBOX URL is not configured.");
        var iboxId = _configuration["IBOXSettings:IBOXId"] ?? throw new InvalidOperationException("IBOX ID is not configured.");

        var order = await _orderService.GetOpenOrderAsync<Order>(token: token);

        var request = new
        {
            transactionAmount = order.OrderGames.Sum(og => (og.Price - og.Discount) * og.Quantity),
            accountNumber = iboxId,
            invoiceNumber = order.Id.ToString(),
        };

        var response = await _httpClient.PostAsJsonAsync(paymentUrl, request, token);

        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadFromJsonAsync<TerminalResponse>(token);
            await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Paid, token); // Update order status to Paid

            var responseDto = new TerminalResponseDto
            {
                UserId = order.CustomerId,
                OrderId = order.Id,
                PaymentDate = DateTime.Now,
                Sum = responseContent.Amount,
            };

            return responseDto;
        }

        await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Cancelled, token); // Update order status to Cancelled
        return new TerminalResponseDto();
    }

    public async Task<bool> ProcessVisaPaymentsAsync(VisaRequestDto request, CancellationToken token)
    {
        var paymentUrl = _configuration["VisaSettings:VisaUrl"] ?? throw new InvalidOperationException("Visa Payment URL is not configured.");

        var order = await _orderService.GetOpenOrderAsync<Order>(token: token);

        var visaRequest = new VisaRequest
        {
            TransactionAmount = order.OrderGames.Sum(og => (og.Price - og.Discount) * og.Quantity) ?? 0,
            CardHolderName = request.Holder,
            CardNumber = request.CardNumber,
            ExpirationMonth = request.MonthExpire,
            Cvv = request.Cvv2,
            ExpirationYear = request.YearExpire,
        };

        var response = await _httpClient.PostAsJsonAsync(paymentUrl, visaRequest, token);

        if (response.IsSuccessStatusCode)
        {
            await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Paid, token); // Update order status to Paid

            return response.IsSuccessStatusCode; // Payment successful
        }

        await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Cancelled, token); // Update order status to Cancelled
        return response.IsSuccessStatusCode; // Payment failed
    }
}
