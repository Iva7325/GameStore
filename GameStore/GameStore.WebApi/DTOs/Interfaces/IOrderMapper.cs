using GameStore.Data.Entities;
using GameStore.WebApi.DTOs.OrderDTOs;
using MongoDB.Bson;

namespace GameStore.WebApi.DTOs.Interfaces;

public interface IOrderMapper
{
    OrderDto MapOrderToDto(Order order);

    List<OrderDetailsDto> MapOrderDetailsToDto(List<Order> orders);

    OrderDto MapMongoOrderToDto(BsonDocument doc);

    List<OrderDetailsDto> MapMongoOrderDetailsToDto(List<BsonDocument> orders);

    DateTime TryParseDate(string input);
}
