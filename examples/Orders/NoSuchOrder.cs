namespace Orders;

/// <summary>Answer if no order is saved under the id.</summary>
public sealed record NoSuchOrder(Guid OrderId);
