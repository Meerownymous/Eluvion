using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf;
using Orders.Steps;
using Orders.Storage;

namespace Orders.UseCases;

/// <summary>The order saved under the given id.</summary>
public sealed class OrderById(Guid orderId, IOrders orders)
    : UseCaseEnvelope<OneOf<Order, NoSuchOrder>>(
        orderId.AsSeed()
            .Craft(
                new FoundOrder(orders)
            )
    );
