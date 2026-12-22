using OneOf;

namespace Orders.Storage;

/// <summary>The orders of a shop, each saved under its id.</summary>
public interface IOrders
{
    /// <summary>
    /// The order saved under the given id, or NoSuchOrder where none
    /// is.
    /// </summary>
    Task<OneOf<Order, NoSuchOrder>> Order(Guid orderId);

    /// <summary>Saves the given order under its id.</summary>
    Task Save(Order order);

    /// <summary>
    /// Removes the order under the given id, where one is saved.
    /// </summary>
    Task Remove(Guid orderId);
}
