using Eluvion;
using Eluvion.Craft;
using Eluvion.Pushkin;
using Eluvion.UseCase;
using OneOf;
using Pushkin;

Console.WriteLine(
    await new PickupReminding(
        new FirebaseMessaging(File.ReadAllText("account.json"))
    ).Yield(new(Guid.NewGuid(), args[0], "Tea"))
);

/// <summary>Use case that says that an order is ready.</summary>
public sealed class PickupReminding(IMessaging messaging)
    : UseCaseEnvelope<
        PickupReminding.Wish,
        OneOf<Accepted, NoSuchPhone, Failed>
    >(seed =>
        seed
            .Craft(new WishAsPush())
            .Craft(new SentPush(messaging))
    )
{
    /// <summary>Wish to tell a phone about a finished order.</summary>
    public sealed record Wish(
        Guid OrderId, string InstallationId, string Product
    );
}

/// <summary>Push that the wish asks for.</summary>
public sealed class WishAsPush()
    : CraftEnvelope<PickupReminding.Wish, AddressedPush>(wish =>
        new AddressedPush(
            wish.InstallationId,
            new Push(
                wish.OrderId,
                $"{wish.Product} is ready",
                "Pick it up at the counter.",
                new Dictionary<string, string>(),
                "orders",
                DateTimeOffset.UtcNow.AddHours(1)
            )
        )
    );
