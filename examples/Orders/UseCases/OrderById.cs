using Eluvion.Seed;
using OneOf;
using Orders.Steps;
using Orders.Storage;

namespace Orders.UseCases;

/// <summary>The order saved under the given id.</summary>
public sealed class OrderById(Guid orderId, IOrders orders)
    : SeedEnvelope<OneOf<Order, NoSuchOrder>>(
        orderId.AsSeed()
            .Craft(
                new FoundOrder(orders)
            )
    );
