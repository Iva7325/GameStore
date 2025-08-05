using GameStore.Data.Entities;
using GameStore.Data.MongoDb.Services;
using GameStore.Data.Repository;
using GameStore.Data.Repository.Interfaces;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.OrderDTOs;
using GameStore.WebApi.DTOs.PaymentDTOs;
using GameStore.WebApi.Payments;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace GameStore.WebApi.Controllers;
[Route("[controller]")]
[ApiController]
#pragma warning disable S6960 // Controllers should not have mixed responsibilities
public class OrdersController(
    IEnumerable<IOrderService> orderServices,
    IOrderMapper orderMapper,
    IPaymentsService paymentsService) : ControllerBase
#pragma warning restore S6960 // Controllers should not have mixed responsibilities
{
    private readonly IOrderService _orderService = orderServices.First(service => service is OrderService);
    private readonly IOrderService _mongoOrderService = orderServices.First(service => service is MongoOrdersRepository);
    private readonly IOrderMapper _orderMapper = orderMapper;
    private readonly IPaymentsService _paymentsService = paymentsService;

    // POST /games/{key}/buy
    [HttpPost("/games/{key}/buy")]
    public async Task<IActionResult> AddToCartAsync(string key, CancellationToken token = default)
    {
        try
        {
            await _orderService.AddGameToCartAsync(key, token);
            return Ok(); // 200
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    // DELETE /orders/cart/{key}
    [HttpDelete("cart/{key}")]
    public async Task<IActionResult> RemoveFromCartAsync(string key, CancellationToken token = default)
    {
        await _orderService.RemoveGameFromCartAsync(key, token);
        return Ok(); // 200
    }

    // GET /orders/cart
    [HttpGet]
    public async Task<IActionResult> GetPaidOrCancelledOrdersAsync(CancellationToken token = default)
    {
        var sqlOrders = await _orderService.GetPaidOrCancelledOrdersAsync<Order>(token);
        var mongoOrders = await _mongoOrderService.GetPaidOrCancelledOrdersAsync<BsonDocument>(token);

        var combinedOrders = sqlOrders
        .Select(_orderMapper.MapOrderToDto)
        .Concat(mongoOrders.Select(_orderMapper.MapMongoOrderToDto))
        .OrderByDescending(o => o.Date)
        .ToList();

        return Ok(combinedOrders); // 200
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetOrdersHistoryAsync([FromQuery] string? start, [FromQuery] string? end, CancellationToken token = default)
    {
        var sqlOrders = await _orderService.GetPaidOrCancelledOrdersAsync<Order>(token);
        var mongoOrders = await _mongoOrderService.GetPaidOrCancelledOrdersAsync<BsonDocument>(token);

        var combinedOrders = sqlOrders
            .Select(_orderMapper.MapOrderToDto)
            .Concat(mongoOrders.Select(_orderMapper.MapMongoOrderToDto));

        if (!string.IsNullOrWhiteSpace(start) && !string.IsNullOrWhiteSpace(end))
        {
            var startDate = _orderMapper.TryParseDate(start);
            var endDate = _orderMapper.TryParseDate(end);

            combinedOrders = combinedOrders
                .Where(o => o.Date >= startDate && o.Date <= endDate);
        }

        var combinedOrdersFiltered = combinedOrders
            .OrderByDescending(o => o.Date)
            .ToList();

        return Ok(combinedOrdersFiltered); // 200
    }

    // GET /orders/cart/{customerId}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaidOrCancelledOrdersByIdAsync(Guid id, CancellationToken token = default)
    {
        var sqlOrders = await _orderService.GetPaidOrCancelledOrdersByIdAsync<Order>(id, token); // Explicitly specify the type argument as 'Order'
        var mongoDbOrders = await _mongoOrderService.GetPaidOrCancelledOrdersByIdAsync<BsonDocument>(id, token);

        var combinedOrders = sqlOrders
            .Select(_orderMapper.MapOrderToDto)
            .Concat(mongoDbOrders.Select(_orderMapper.MapMongoOrderToDto));

        return Ok(combinedOrders); // 200
    }

    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetOrderDetailsAsync(Guid id, CancellationToken token = default)
    {
        var order = await _orderService.GetOrderDetailsAsync<Order>(id, token);
        if (order is not null && order.Count != 0)
        {
            return Ok(_orderMapper.MapOrderDetailsToDto(order));
        }

        var mongoOrder = await _mongoOrderService.GetOrderDetailsAsync<BsonDocument>(id, token);

        var dto = _orderMapper.MapMongoOrderDetailsToDto(mongoOrder);
        return Ok(dto);
    }

    [HttpGet("cart")]
    public async Task<IActionResult> GetCartAsync(CancellationToken token = default)
    {
        var order = await _orderService.GetOpenOrderAsync<Order>(Guid.Empty, token);

        if (order is null)
        {
            return NoContent();
        }

        var orders = new List<Order> { order };

        return Ok(_orderMapper.MapOrderDetailsToDto(orders)); // 200
    }

    [HttpGet("payment-methods")]
    [ProducesResponseType(typeof(ICollection<PaymentMethodDto>), StatusCodes.Status200OK)]
    public IActionResult GetPaymentMethods()
    {
        var paymentMethods = PaymentMethodData.GetPaymentMethods();
        return Ok(new PaymentMethodsResponseDto { PaymentMethods = paymentMethods });
    }

    [HttpPost("payment")]
    public async Task<IActionResult> ProcessPaymentAsync([FromBody] PaymentRequestDto request, CancellationToken token)
    {
        switch (request.Method)
        {
            case "IBox terminal":
                var response = await _paymentsService.ProcessIboxPaymentAsync(token);
                return Ok(response);

            case "Visa":

                if (request.Model is null)
                {
                    return BadRequest("Visa payment model is required.");
                }

                var status = await _paymentsService.ProcessVisaPaymentsAsync(request.Model, token);
                return Ok(status);

            case "Bank":

                var invoiceBytes = await _paymentsService.GetGeneratedPfdAsync(token); // Generate PDF

                return File(invoiceBytes, "application/pdf", $"invoice.pdf");

            default:
                return BadRequest("Invalid payment method.");
        }
    }

    [HttpPatch("details/{id}/quantity")]
    public async Task<IActionResult> UpdateOrderDetailQuantityAsync(Guid id, [FromBody] UpdateOrderDetailQuantityRequest request, CancellationToken token = default)
    {
        var result = await _orderService.UpdateOrderDetailQuantityAsync(id, request.GameId, request.NewQuantity, token);

        return !result.Succeeded ? NotFound(result.ErrorMessage) : NoContent();
    }

    [HttpDelete("details")]
    public async Task<IActionResult> DeleteOrderDetailAsync(
        [FromQuery] Guid orderId,
        [FromQuery] Guid gameId,
        CancellationToken token = default)
    {
        var result = await _orderService.DeleteOrderDetailAsync(orderId, gameId, token);

        return !result.Succeeded ? NotFound(result.ErrorMessage) : NoContent();
    }

    [HttpPost("{id}/ship")]
    public async Task<IActionResult> ShipOrderAsync(Guid id, CancellationToken token = default)
    {
        var result = await _orderService.ShipOrderAsync(id, token);

        return !result.Succeeded ? BadRequest(result.ErrorMessage) : NoContent();
    }

    [HttpPost("{orderId}/details/{key}")]
    public async Task<IActionResult> AddOrderDetailAsync(Guid orderId, string key, CancellationToken token = default)
    {
        var result = await _orderService.AddGameToOrderAsync(orderId, key, token);

        return result.Succeeded ? NoContent() : BadRequest(result.ErrorMessage);
    }
}
