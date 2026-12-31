using OneOf;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>Orders that answer nothing until the token is cancelled.</summary>
public sealed class UnansweringOrders : IOrders
{
    public async Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId, CancellationToken cancel = default)
    {
        await Task.Delay(Timeout.Infinite, cancel);
        return new NoSuchOrder(orderId);
    }

    public Task Save(Order order) => Task.Delay(Timeout.Infinite);

    public Task Remove(Guid orderId) => Task.Delay(Timeout.Infinite);
}
