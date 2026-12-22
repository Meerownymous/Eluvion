namespace Orders;

/// <summary>
/// The refusal of an order the shop cannot accept, with the reason.
/// </summary>
public sealed record Unacceptable(string Reason);
