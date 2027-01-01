using Eluvion.Craft;
using Eluvion.Refusal;
using OneOf;
using Orders.UseCases;
using Tonga;

namespace Orders.Steps;

/// <summary>
/// Unacceptable if the order has no pieces.
/// </summary>
public sealed class EmptyOrder()
    : CraftEnvelope<Order, IOptional<OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>>>(
        new ConditionalCraft<Order, OneOf<OrderPlacement.Placed, Unacceptable, OutOfStock>>(
            new IsEmpty(),
            new Unacceptable("An order holds one piece at least.")
        )
    );
