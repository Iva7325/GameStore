using GameStore.Data.PredefinedValues;
using GameStore.Data.Repository;
using GameStore.Data.Repository.Interfaces;
using MongoDB.Bson;
using MongoDB.Driver;

namespace GameStore.Data.MongoDb.Services;
public class MongoOrdersRepository(IMongoDatabase database) : IOrderService
{
    private readonly IMongoCollection<BsonDocument> _ordersCollection =
        database.GetCollection<BsonDocument>("orders");

    private readonly IMongoCollection<BsonDocument> _ordersDetailsCollection =
        database.GetCollection<BsonDocument>("order-details");

    public Task AddGameToCartAsync(string gameKey, CancellationToken token = default)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> AddGameToOrderAsync(Guid orderId, string gameKey, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> DeleteOrderDetailAsync(Guid orderId, Guid gameId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<T> GetOpenOrderAsync<T>(Guid clientId = default, CancellationToken token = default)
    {
        throw new NotImplementedException();
    }

    public async Task<List<T>> GetOrderDetailsAsync<T>(Guid orderId, CancellationToken token = default)
    {
        var ordersList = await GetPaidOrCancelledOrdersByIdAsync<BsonDocument>(orderId, token);
        var order = ordersList.FirstOrDefault()
            ?? throw new KeyNotFoundException($"Order with ID: {orderId} not found.");

        var orderIntId = order["OrderID"].ToInt32();
        var filter = Builders<BsonDocument>.Filter.Eq("OrderID", orderIntId);

        var orderDetails = await _ordersDetailsCollection.Find(filter).ToListAsync(token);

        // Convert the BSON documents to the generic type T
        var result = orderDetails.OfType<T>().ToList();

        return result;
    }

    public async Task<List<T>> GetPaidOrCancelledOrdersAsync<T>(CancellationToken token = default)
    {
        var orders = await _ordersCollection.Find(FilterDefinition<BsonDocument>.Empty).ToListAsync(token);

        var result = orders.OfType<T>().ToList();

        return result;
    }

    public async Task<List<T>> GetPaidOrCancelledOrdersByIdAsync<T>(Guid orderId, CancellationToken token = default)
    {
        var stringId = orderId.ToString("N")[8..];
        var filter = Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(stringId));
        var orders = await _ordersCollection.Find(filter).ToListAsync(token);

        // Convert the BSON documents to the generic type T
        var result = orders.OfType<T>().ToList();

        return result;
    }

    public Task RemoveGameFromCartAsync(string gameKey, CancellationToken token = default)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> ShipOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult> UpdateOrderDetailQuantityAsync(Guid orderDetailId, Guid gameId, int newQuantity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status, CancellationToken token = default)
    {
        throw new NotImplementedException();
    }
}