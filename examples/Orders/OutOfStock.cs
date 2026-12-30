namespace Orders;

/// <summary>
/// Refusal of an order for more pieces than there are in stock.
/// </summary>
public sealed record OutOfStock(string Product);
