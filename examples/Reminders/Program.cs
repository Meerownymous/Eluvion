using Eluvion;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Pushkin;
using Eluvion.Seed;
using Eluvion.UseCase;
using OneOf.Types;
using Pushkin;

await new PickupReminding(
    new FirebaseMessaging(File.ReadAllText("account.json")),
    new PrintedAnswer()
).Yield(new(Guid.NewGuid(), args[0], "Tea"));

/// <summary>Use case that says that an order is ready.</summary>
public sealed class PickupReminding(
    IMessaging messaging,
    IEffect<AnsweredPush> onAnswer
) : UseCaseEnvelope<PickupReminding.Wish, Success>(seed =>
    seed
        .Craft(new WishAsPush())
        .Effect(new PushMessage(messaging, onAnswer))
        .Craft(_ => new Success())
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

/// <summary>Effect that prints what came of a push.</summary>
public sealed class PrintedAnswer()
    : EffectEnvelope<AnsweredPush>(answered =>
        Console.WriteLine(
            answered.Answer.Match(
                accepted => $"Sent as {accepted.MessageId}",
                noSuchPhone => $"Unknown phone: {noSuchPhone.Reason}",
                failed => $"Not sent: {failed.Reason}"
            )
        )
    );
