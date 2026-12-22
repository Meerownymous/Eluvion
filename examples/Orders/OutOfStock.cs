namespace Orders;

/// <summary>
/// The refusal of an order for more pieces than the stock has.
/// </summary>
public sealed record OutOfStock(string Product);
