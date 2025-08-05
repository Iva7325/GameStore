using GameStore.Data.Entities;
using GameStore.Data.Helper;
using GameStore.Data.PredefinedValues;
using GameStore.Data.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GameStore.Data.Repository;
public class OrderService(GameStoreDbContext context, ILogger<OrderService> logger) : IOrderService
{
    private readonly GameStoreDbContext _context = context;
    private readonly ILogger<OrderService> _logger = logger;

    // Stub for current customer
    private readonly Guid _customerId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public async Task AddGameToCartAsync(string gameKey, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(AddGameToCartAsync)} started");

        _logger.LogServiceInfo($"Started method to get game entity by Key: {gameKey}");
        var game = await _context.Games
            .AsNoTracking()
            .FirstOrDefaultAsync(g => string.Equals(g.Key, gameKey), token)
            ?? throw new KeyNotFoundException($"Game with Key: {gameKey} not found");

        _logger.LogServiceInfo($"Game entity by Key: {gameKey} retrieved successfully");

        _logger.LogServiceInfo($"Started method to get order entity by CustomerId: {_customerId} and Status: {OrderStatus.Open}");

        var order = await _context.Orders
            .Include(o => o.OrderGames)
            .FirstOrDefaultAsync(o => o.CustomerId == _customerId && o.Status == OrderStatus.Open, token);

        if (order is null)
        {
            _logger.LogServiceInfo($"Order entity by CustomerId: {_customerId} and Status: {OrderStatus.Open} not found, creating new order");
            order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = _customerId,
                Status = OrderStatus.Open,
                Date = DateTime.UtcNow,
                OrderGames =
                    [],
            };

            _logger.LogServiceInfo($"New order entity created with ID: {order.Id}");

            var savedOrder = _context.Orders.Add(order);

            _logger.LogServiceInfo($"Order saved into database: {savedOrder}");
        }

        var orderGame = order.OrderGames.FirstOrDefault(og => og.ProductId == game.Id);
        if (orderGame != null)
        {
            orderGame.Quantity += 1;
        }
        else
        {
            order.OrderGames.Add(new OrderGame
            {
                OrderId = order.Id,
                ProductId = game.Id,
                Quantity = 1,
                Price = game.Price,
                Discount = game.Discount,
            });
        }

        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"Order with ID: {order.Id} updated successfully, game added to cart");
        _logger.LogServiceInfo($"{nameof(AddGameToCartAsync)} completed.");
    }

    public async Task RemoveGameFromCartAsync(string gameKey, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(RemoveGameFromCartAsync)} started");

        var order = await _context.Orders
            .Include(o => o.OrderGames)
            .ThenInclude(og => og.Game)
            .FirstOrDefaultAsync(o => o.CustomerId == _customerId && o.Status == OrderStatus.Open, token);

        if (order is null)
        {
            _logger.LogServiceInfo($"Order entity by CustomerId: {_customerId} and Status: {OrderStatus.Open} not found, nothing to remove");
            return;
        }

        _logger.LogServiceInfo($"Order entity by CustomerId: {_customerId} and Status: {OrderStatus.Open} retrieved successfully");

        var item = order.OrderGames.FirstOrDefault(og => string.Equals(og.Game.Key, gameKey, StringComparison.OrdinalIgnoreCase));

        if (item is not null)
        {
            _logger.LogServiceInfo($"OrderGame entity by GameKey: {gameKey} retrieved successfully, removing from order");

            order.OrderGames.Remove(item);

            if (order.OrderGames.Count == 0)
            {
                _context.Orders.Remove(order); // Remove the order if no games are left
            }

            await _context.SaveChangesAsync(token);

            _logger.LogServiceInfo($"OrderGame entity by GameKey: {gameKey} removed successfully, order updated");
        }

        _logger.LogServiceInfo($"{nameof(RemoveGameFromCartAsync)} completed.");
    }

    public async Task<List<T>> GetPaidOrCancelledOrdersAsync<T>(CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPaidOrCancelledOrdersAsync)} started");

        var orders = await _context.Orders
            .Include(o => o.OrderGames)
            .ThenInclude(og => og.Game)
            .AsNoTracking()
            .Where(o => o.Status == OrderStatus.Paid || o.Status == OrderStatus.Cancelled)
            .OrderByDescending(o => o.Date)
            .ToListAsync(token);

        var result = orders.OfType<T>().ToList();

        _logger.LogServiceInfo($"{nameof(GetPaidOrCancelledOrdersAsync)} completed, Retrieved {orders.Count} orders from repository");

        return result;
    }

    public async Task<List<T>> GetPaidOrCancelledOrdersByIdAsync<T>(Guid orderId, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetPaidOrCancelledOrdersByIdAsync)} started");

        var orders = await _context.Orders
            .Include(o => o.OrderGames)
            .ThenInclude(og => og.Game)
            .AsNoTracking()
            .Where(o => o.Id == orderId && (o.Status == OrderStatus.Paid || o.Status == OrderStatus.Cancelled))
            .OrderByDescending(o => o.Date)
            .ToListAsync(token);

        var result = orders.OfType<T>().ToList();

        _logger.LogServiceInfo($"{nameof(GetPaidOrCancelledOrdersByIdAsync)} completed, Retrieved {orders.Count} orders from repository");

        return result;
    }

    public async Task<List<T>> GetOrderDetailsAsync<T>(Guid orderId, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(GetOrderDetailsAsync)} started");

        var orders = await _context.Orders
            .Include(o => o.OrderGames)
            .ThenInclude(og => og.Game)
            .AsNoTracking()
            .Where(o => o.Id == orderId)
            .ToListAsync(token);

        _logger.LogServiceInfo($"Retrieved orders for ID: {orderId}");

        return
            [.. orders.OfType<T>()];
    }

    public async Task<T> GetOpenOrderAsync<T>(Guid clientId = default, CancellationToken token = default)
    {
        var effectiveClientId = clientId == Guid.Empty ? _customerId : clientId;

        _logger.LogServiceInfo($"{nameof(GetOpenOrderAsync)} started for CustomerId: {effectiveClientId}");

        var order = await _context.Orders
            .Include(o => o.OrderGames)
            .ThenInclude(og => og.Game)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.CustomerId == effectiveClientId && o.Status == OrderStatus.Open, token);

        if (order is null)
        {
            _logger.LogServiceInfo($"No open order found for CustomerId: {effectiveClientId}");
            return default; // Return default value for type T if order is not found
        }

        _logger.LogServiceInfo($"Open order found for CustomerId: {effectiveClientId} with ID: {order.Id}");

        if (order is T result)
        {
            return result;
        }
        else
        {
            _logger.LogServiceWarning($"Unable to cast order with ID: {order.Id} to type {typeof(T).Name}");
            throw new InvalidCastException($"Unable to cast order with ID: {order.Id} to type {typeof(T).Name}");
        }
    }

    public async Task UpdateOrderStatusAsync(Guid orderId, OrderStatus status, CancellationToken token = default)
    {
        _logger.LogServiceInfo($"{nameof(UpdateOrderStatusAsync)} started for OrderId: {orderId} with Status: {status}");

        var order = await _context.Orders
            .Include(o => o.OrderGames)
            .ThenInclude(og => og.Game)
            .FirstOrDefaultAsync(o => o.Id == orderId, token);

        order.Status = status;
        _context.Orders.Update(order);
        await _context.SaveChangesAsync(token);

        _logger.LogServiceInfo($"Order with ID: {orderId} status changed to {status} successfully");
    }

    public async Task<ServiceResult> UpdateOrderDetailQuantityAsync(Guid orderDetailId, Guid gameId, int newQuantity, CancellationToken cancellationToken = default)
    {
        if (newQuantity <= 0)
        {
            return ServiceResult.Fail("Quantity must be greater than zero.");
        }

        var orderDetail = await _context.OrderGames.FindAsync([orderDetailId, gameId], cancellationToken);
        if (orderDetail is null)
        {
            return ServiceResult.Fail($"Order detail with ID '{orderDetailId}' was not found.");
        }

        orderDetail.Quantity = newQuantity;
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> DeleteOrderDetailAsync(Guid orderId, Guid gameId, CancellationToken cancellationToken = default)
    {
        var orderDetail = await _context.OrderGames.FindAsync([orderId, gameId], cancellationToken);

        if (orderDetail is null)
        {
            return ServiceResult.Fail($"Order detail with OrderId '{orderId}' and GameId '{gameId}' was not found.");
        }

        _context.OrderGames.Remove(orderDetail);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> ShipOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders.FindAsync([orderId], cancellationToken);

        if (order is null)
        {
            return ServiceResult.Fail($"Order with ID '{orderId}' was not found.");
        }

        if (order.Status != OrderStatus.Paid)
        {
            return ServiceResult.Fail("Only orders with 'Paid' status can be shipped.");
        }

        order.Status = OrderStatus.Shipped;
        order.ShippedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }

    public async Task<ServiceResult> AddGameToOrderAsync(Guid orderId, string gameKey, CancellationToken cancellationToken = default)
    {
        var order = await _context.Orders.FindAsync([orderId], cancellationToken);

        if (order.Status is OrderStatus.Shipped)
        {
            return ServiceResult.Fail("Cannot add games to an order that has already been shipped.");
        }

        var game = await _context.Games
            .Include(g => g.GameGenres)
            .Include(g => g.GamePlatforms)
            .Include(g => g.Publisher)
            .Include(g => g.Comments)
            .AsNoTracking()
            .FirstOrDefaultAsync(g => string.Equals(g.Key, gameKey), cancellationToken);

        if (order is null || game is null)
        {
            return ServiceResult.Fail("Order or Game not found");
        }

        var orderGame = new OrderGame
        {
            OrderId = orderId,
            ProductId = game.Id,
            Price = game.Price,
            Discount = game.Discount,
        };

        var exists = await _context.OrderGames.FindAsync([orderId, game.Id], cancellationToken);

        if (exists is not null)
        {
            exists.Quantity++;
            _context.OrderGames.Update(exists);
        }
        else
        {
            orderGame.Quantity = 1;
            _context.OrderGames.Add(orderGame);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResult.Success();
    }
}