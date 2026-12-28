using Eluvion.UseCase;
using OneOf;
using Orders.Steps;
using Orders.Storage;
using Tonga;

namespace Orders.UseCases;

/// <summary>The order saved under the given id.</summary>
public sealed class OrderById(IOrders orders)
    : UseCaseEnvelope<Guid, OneOf<Order, NoSuchOrder>>(seed =>
        seed
            .Craft(new FoundOrder(orders))
    );
