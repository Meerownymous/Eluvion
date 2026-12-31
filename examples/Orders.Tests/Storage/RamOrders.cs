using System.Collections.Concurrent;
using OneOf;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>Orders kept in memory.</summary>
public sealed class RamOrders : IOrders
{
    private readonly ConcurrentDictionary<Guid, Order> saved = new();

    public Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId, CancellationToken cancel = default) =>
        Task.FromResult<OneOf<Order, NoSuchOrder>>(
            saved.TryGetValue(orderId, out var order)
                ? order
                : new NoSuchOrder(orderId)
        );

    public Task Save(Order order, CancellationToken cancel = default)
    {
        saved[order.OrderId] = order;
        return Task.CompletedTask;
    }

    public Task Remove(Guid orderId)
    {
        saved.TryRemove(orderId, out _);
        return Task.CompletedTask;
    }
}
