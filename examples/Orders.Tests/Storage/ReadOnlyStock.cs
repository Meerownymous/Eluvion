using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>
/// Stock that shows what is available but fails on every reservation and release.
/// </summary>
public sealed class ReadOnlyStock(IStock inner) : IStock
{
    private const string FAILURE_MESSAGE = "The stock is read only.";

    public Task<int> Available(string product, CancellationToken cancel = default) =>
        inner.Available(product, cancel);

    public Task Reserve(Order order, CancellationToken cancel = default) =>
        Task.FromException(new InvalidOperationException(FAILURE_MESSAGE));

    public Task Release(Guid orderId) =>
        Task.FromException(new InvalidOperationException(FAILURE_MESSAGE));
}
