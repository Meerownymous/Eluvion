using Eluvion.Craft;
using OneOf;
using Tonga;

namespace Orders.Steps;

/// <summary>
/// An empty order, one of no piece, refused as Unacceptable.
/// </summary>
public sealed class EmptyOrder()
    : CraftEnvelope<Order, IOptional<OneOf<Placed, Unacceptable, OutOfStock>>>(
        new ConditionalCraft<Order, OneOf<Placed, Unacceptable, OutOfStock>>(
            new IsEmpty(),
            new Unacceptable("An order holds one piece at least.")
        )
    );
