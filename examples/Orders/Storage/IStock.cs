namespace Orders.Storage;

/// <summary>Stock of a shop, with its pieces of each product.</summary>
public interface IStock
{
    /// <summary>
    /// Number of pieces of the product that no order has reserved.
    /// </summary>
    Task<int> Available(
        string product, CancellationToken cancel = default
    );

    /// <summary>
    /// Reserves the pieces of the order, so that no other order gets them.
    /// </summary>
    Task Reserve(Order order, CancellationToken cancel = default);

    /// <summary>
    /// Ends the reservation of the order with this id, if it has one.
    /// </summary>
    Task Release(Guid orderId);
}
