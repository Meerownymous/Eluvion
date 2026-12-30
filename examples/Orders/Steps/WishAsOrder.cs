using Eluvion.Craft;
using Orders.UseCases;

namespace Orders.Steps;

/// <summary>
/// Order that the wish asks for, with a new id at every yield.
/// </summary>
public sealed class WishAsOrder()
    : CraftEnvelope<OrderPlacement.Wish, Order>(wish =>
        new Order(Guid.NewGuid(), wish.Product, wish.Count)
    );
