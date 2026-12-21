using Orders.Storage;

namespace Orders.Tests.Storage;

/// <summary>
/// A stock that answers what the given stock has and fails at every
/// reservation and release.
/// </summary>
public sealed class ReadOnlyStock(IStock inner) : IStock
{
    private const string FAILURE_MESSAGE = "The stock is read only.";

    public Task<int> Available(string product) =>
        inner.Available(product);

    public Task Reserve(Order order) =>
        Task.FromException(
            new InvalidOperationException(FAILURE_MESSAGE)
        );

    public Task Release(Guid orderId) =>
        Task.FromException(
            new InvalidOperationException(FAILURE_MESSAGE)
        );
}
