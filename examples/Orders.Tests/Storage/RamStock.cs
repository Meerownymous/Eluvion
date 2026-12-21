using System.Collections.Concurrent;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>
/// A stock kept in the process, of the given pieces of each product.
/// </summary>
public sealed class RamStock(IReadOnlyDictionary<string, int> pieces)
    : IStock
{
    /// <summary>A stock of the given count of one product.</summary>
    public RamStock(string product, int count) : this(
        new Dictionary<string, int> { [product] = count }
    )
    { }

    private readonly ConcurrentDictionary<Guid, Order> reserved = new();

    public Task<int> Available(string product) =>
        Task.FromResult(
            pieces.GetValueOrDefault(product) - Reserved(product)
        );

    public Task Reserve(Order order)
    {
        reserved[order.OrderId] = order;
        return Task.CompletedTask;
    }

    public Task Release(Guid orderId)
    {
        reserved.TryRemove(orderId, out _);
        return Task.CompletedTask;
    }

    private int Reserved(string product) =>
        reserved.Values
            .Where(order => order.Product == product)
            .Sum(order => order.Count);
}
