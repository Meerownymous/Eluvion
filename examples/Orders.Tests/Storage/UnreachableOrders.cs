using OneOf;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>Orders whose store is down, so every call fails.</summary>
public sealed class UnreachableOrders : IOrders
{
    private const string FAILURE_MESSAGE = "The store is down.";

    public Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId) =>
        Task.FromException<OneOf<Order, NoSuchOrder>>(
            new IOException(FAILURE_MESSAGE)
        );

    public Task Save(Order order) =>
        Task.FromException(
            new IOException(FAILURE_MESSAGE)
        );

    public Task Remove(Guid orderId) =>
        Task.FromException(
            new IOException(FAILURE_MESSAGE)
        );
}
