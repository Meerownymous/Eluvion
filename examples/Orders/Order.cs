namespace Orders;

/// <summary>Order for some pieces of one product.</summary>
public sealed record Order(Guid OrderId, string Product, int Count);
