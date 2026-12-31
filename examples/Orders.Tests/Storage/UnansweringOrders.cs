using OneOf;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>Orders that never answer.</summary>
public sealed class UnansweringOrders : IOrders
{
    public async Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId, CancellationToken cancel = default)
    {
        await Task.Delay(Timeout.Infinite, cancel);
        return new NoSuchOrder(orderId);
    }

    public Task Save(Order order, CancellationToken cancel = default) => Task.Delay(Timeout.Infinite, cancel);

    public Task Remove(Guid orderId) => Task.Delay(Timeout.Infinite);
}
