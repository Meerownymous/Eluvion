namespace Orders;

/// <summary>The answer where no order is saved under the id.</summary>
public sealed record NoSuchOrder(Guid OrderId);
