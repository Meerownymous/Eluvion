using System.Collections.Concurrent;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>
/// A stock kept in the process, of the goods on the given shelf.
/// </summary>
public sealed class RamStock(IReadOnlyDictionary<string, int> shelf)
    : IStock
{
    /// <summary>A stock of a shelf that holds one product.</summary>
    public RamStock(string product, int pieces) : this(
        new Dictionary<string, int> { [product] = pieces }
    )
    { }

    private readonly ConcurrentDictionary<Guid, Order> reserved = new();

    public Task<int> Available(string product) =>
        Task.FromResult(
            shelf.GetValueOrDefault(product) - Reserved(product)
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
