namespace Orders;

/// <summary>
/// The refusal of an order for more of the product than the shelf
/// holds.
/// </summary>
public sealed record OutOfStock(string Product);
