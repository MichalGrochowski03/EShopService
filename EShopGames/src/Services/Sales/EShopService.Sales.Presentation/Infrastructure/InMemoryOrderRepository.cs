using System.Collections.Concurrent;
using EShopService.Sales.Application.Repositories;
using EShopService.Sales.Domain.Aggregates;

namespace EShopService.Sales.Presentation.Infrastructure;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order>
        _storage = new();

    public Task<Order?> GetByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _storage.TryGetValue(orderId, out var order);

        return Task.FromResult(order);
    }

    public Task SaveAsync(
        Order order,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _storage[order.Id] = order;

        return Task.CompletedTask;
    }
}