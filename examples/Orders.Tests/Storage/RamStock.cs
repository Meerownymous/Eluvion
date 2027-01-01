using System.Collections.Concurrent;
using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>
/// Stock kept in memory, with a number of pieces for each product.
/// </summary>
public sealed class RamStock(IReadOnlyDictionary<string, int> pieces)
    : IStock
{
    /// <summary>Stock with this many pieces of one product.</summary>
    public RamStock(string product, int count) : this(new Dictionary<string, int> { [product] = count })
    { }

    private readonly ConcurrentDictionary<Guid, Order> reserved = new();

    public Task<int> Available(string product, CancellationToken cancel = default) =>
        Task.FromResult(
            pieces.GetValueOrDefault(product, 0) - Reserved(product)
        );

    public Task Reserve(Order order, CancellationToken cancel = default)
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
