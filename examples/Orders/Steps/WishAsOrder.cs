using Eluvion.Craft;
using Orders.UseCases;

namespace Orders.Steps;

/// <summary>
/// The order the wish asks for, under a new id for every yield.
/// </summary>
public sealed class WishAsOrder()
    : CraftEnvelope<OrderPlacement.Wish, Order>(wish =>
        new Order(Guid.NewGuid(), wish.Product, wish.Count)
    );
