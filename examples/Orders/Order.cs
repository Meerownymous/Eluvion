namespace Orders;

/// <summary>An order of some pieces of one product.</summary>
public sealed record Order(Guid OrderId, string Product, int Count);
