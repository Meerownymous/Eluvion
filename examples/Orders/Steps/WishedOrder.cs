using Eluvion.Seed;
using Orders.UseCases;

namespace Orders.Steps;

/// <summary>
/// The order the wish asks for, under a new id for every yield.
/// </summary>
public sealed class WishedOrder(OrderPlacement.Wish wish)
    : SeedEnvelope<Order>(() =>
        Task.FromResult(
            new Order(Guid.NewGuid(), wish.Product, wish.Count)
        )
    );
