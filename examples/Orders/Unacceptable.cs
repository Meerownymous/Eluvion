namespace Orders;

/// <summary>
/// Refusal of an order that the shop can't accept, with the reason.
/// </summary>
public sealed record Unacceptable(string Reason);
