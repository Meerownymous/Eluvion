namespace Orders.Storage;

/// <summary>The goods on the shelf of a shop.</summary>
public interface IStock
{
    /// <summary>
    /// How many pieces of the given product the shelf holds that no
    /// order has reserved.
    /// </summary>
    Task<int> Available(string product);

    /// <summary>
    /// Reserves the pieces of the given order, so no other order gets
    /// them.
    /// </summary>
    Task Reserve(Order order);

    /// <summary>
    /// Ends the reservation of the order under the given id, where it
    /// has one.
    /// </summary>
    Task Release(Guid orderId);
}
