using OneOf;

namespace Orders.Storage;

/// <summary>Orders of a shop, each saved under its id.</summary>
public interface IOrders
{
    /// <summary>
    /// Order with this id, or NoSuchOrder if there is none.
    /// </summary>
    Task<OneOf<Order, NoSuchOrder>> Order(
        Guid orderId, CancellationToken cancel = default
    );

    /// <summary>Saves the order under its id.</summary>
    Task Save(Order order, CancellationToken cancel = default);

    /// <summary>
    /// Removes the order with this id, if there is one.
    /// </summary>
    Task Remove(Guid orderId);
}
