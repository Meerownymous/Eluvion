using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>Stock kept in memory, with five pieces of tea.</summary>
public sealed class TeaStock : IStock
{
    private readonly IStock stock = new RamStock("Tea", 5);

    public Task<int> Available(string product, CancellationToken cancel = default) =>
        stock.Available(product, cancel);

    public Task Reserve(Order order, CancellationToken cancel = default) =>
        stock.Reserve(order, cancel);

    public Task Release(Guid orderId) =>
        stock.Release(orderId);
}
