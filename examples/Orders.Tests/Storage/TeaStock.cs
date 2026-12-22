using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>A stock kept in the process, of five pieces of tea.</summary>
public sealed class TeaStock : IStock
{
    private readonly IStock stock = new RamStock("Tea", 5);

    public Task<int> Available(string product) =>
        stock.Available(product);

    public Task Reserve(Order order) =>
        stock.Reserve(order);

    public Task Release(Guid orderId) =>
        stock.Release(orderId);
}
