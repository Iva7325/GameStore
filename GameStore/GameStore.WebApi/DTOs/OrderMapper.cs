using System.Globalization;
using System.Text.RegularExpressions;
using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.Interfaces;
using GameStore.WebApi.DTOs.OrderDTOs;
using MongoDB.Bson;

namespace GameStore.WebApi.DTOs;

public partial class OrderMapper : IOrderMapper
{
    public OrderDto MapOrderToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            CustomerId = order.CustomerId.ToString(),
            Date = order.Date.HasValue ? new DateTimeOffset(order.Date.Value) : null,
        };
    }

    public List<OrderDetailsDto> MapOrderDetailsToDto(List<Order> orders)
    {
        var orderDetailsList = orders.SelectMany(order => order.OrderGames.Select(og => new OrderDetailsDto
        {
            ProductId = og.ProductId.ToString(),
            Price = og.Price,
            Quantity = og.Quantity,
            Discount = og.Discount,
        })).ToList();

        return orderDetailsList;
    }

    public List<OrderDetailsDto> MapMongoOrderDetailsToDto(List<BsonDocument> orders)
    {
        var orderDetailsList = orders.Select(order => new OrderDetailsDto
        {
            ProductId = order["ProductID"].ToString() ?? string.Empty,
            Price = order["UnitPrice"].ToDouble(),
            Quantity = order["Quantity"].ToInt32(),
            Discount = order["Discount"].ToInt32(),
        }).ToList();

        return orderDetailsList;
    }

    public OrderDto MapMongoOrderToDto(BsonDocument doc)
    {
        var id = doc["_id"].ToString().PadLeft(32, '0') ?? string.Empty;

        var customerId = doc["CustomerID"].ToString() ?? string.Empty;

        var dateValue = doc["OrderDate"].ToString() ?? string.Empty;

        var date = DateTimeOffset.Parse(dateValue, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);

        return new OrderDto
        {
            Id = Guid.Parse(id),
            CustomerId = customerId,
            Date = date,
        };
    }

    public DateTime TryParseDate(string input)
    {
        // Try parsing with common formats (you can add more if needed)
        var cleaned = ParenthesesRegex().Replace(input, string.Empty);

        // Replace GMT+0400 with +04:00 to make it ISO 8601 compatible
        cleaned = GmtOffsetRegex().Replace(cleaned, match =>
        {
            var sign = match.Groups[1].Value;
            if (string.IsNullOrEmpty(sign))
            {
                sign = "+";
            }

            return $"{sign}{match.Groups[2].Value}:{match.Groups[3].Value}";
        });

        // Fallback to general parsing
        DateTime.TryParse(cleaned, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var date);

        return date;
    }

    [GeneratedRegex(@"\s*\(.*?\)")]
    private static partial Regex ParenthesesRegex();

    [GeneratedRegex(@"GMT\s*([+-]?)(\d{2})(\d{2})")]
    private static partial Regex GmtOffsetRegex();
}
