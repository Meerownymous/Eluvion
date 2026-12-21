using Eluvion.Craft;
using OneOf;

namespace Orders.Steps;

/// <summary>Unacceptable, where the order holds no piece.</summary>
public sealed class EmptyOrder()
    : CaseEnvelope<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
        new IsEmpty(),
        new Unacceptable("An order holds one piece at least.")
    );
