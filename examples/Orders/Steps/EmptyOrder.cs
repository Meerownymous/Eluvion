using Eluvion.Craft;
using OneOf;

namespace Orders.Steps;

/// <summary>
/// An empty order, one of no piece, refused as Unacceptable.
/// </summary>
public sealed class EmptyOrder()
    : CaseEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
        new IsEmpty(),
        new Unacceptable("An order holds one piece at least.")
    );
