using GameStore.Data.PredefinedValues;

namespace GameStore.Data.Repository.Interfaces;
public interface IOrderService
{
    Task AddGameToCartAsync(string gameKey, CancellationToken token = default);

    Task RemoveGameFromCartAsync(string gameKey, CancellationToken token = default);

    Task<List<T>> GetPaidOrCancelledOrdersAsync<T>(CancellationToken token = default);

    Task<List<T>> GetPaidOrCancelledOrdersByIdAsync<T>(Guid orderId, CancellationToken token = default);

    Task<List<T>> GetOrderDetailsAsync<T>(Guid orderId, CancellationToken token = default);

    Task<T> GetOpenOrderAsync<T>(Guid clientId = default, CancellationToken token = default);

    Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status, CancellationToken token = default);

    Task<ServiceResult> UpdateOrderDetailQuantityAsync(Guid orderDetailId, Guid gameId, int newQuantity, CancellationToken cancellationToken = default);

    Task<ServiceResult> DeleteOrderDetailAsync(Guid orderId, Guid gameId, CancellationToken cancellationToken = default);

    Task<ServiceResult> ShipOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    Task<ServiceResult> AddGameToOrderAsync(Guid orderId, string gameKey, CancellationToken cancellationToken = default);
}