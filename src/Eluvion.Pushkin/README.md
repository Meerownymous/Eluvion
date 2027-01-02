# Eluvion.Pushkin

With this package, a use case of [Eluvion](https://github.com/Meerownymous/Eluvion) sends a push to a phone as one of its steps. [Pushkin](https://www.nuget.org/packages/Pushkin) sends it through Firebase to Android and iOS.

```bash
dotnet add package Eluvion.Pushkin
```

Both libraries come along with it.

## A whole program

As a customer, I want to hear when my order is ready.

The effect `PushMessage` sends the push and passes it on unchanged. What Firebase answers goes to a second effect, here `PrintedAnswer`. Save the JSON of your service account as `account.json`, and pass the installation id of the phone as the first argument:

```csharp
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
```

## Your effect gets every answer

`PushMessage` needs an effect for the answers, so you can't overlook a push that failed. That effect gets an `AnsweredPush`, which holds the `Push` and its `Answer`. An app can therefore store what came of each push:

| Answer | What it means | What your effect does |
| --- | --- | --- |
| `Accepted` | Firebase took the push | nothing, or it notes that the push is sent |
| `NoSuchPhone` | Firebase no longer knows the installation id | delete the phone |
| `Failed` | Firebase refused the push or couldn't be reached | note the push, and send it again after `RetryAfter` |

If you send a push again with the same id, it replaces the one on the phone. The program takes the id of the order for that.

## What stops the chain

| What happens | What the chain does |
| --- | --- |
| Firebase refuses the push | It goes on, because an answer is never an exception. `.EffectOrRetry(…)` therefore doesn't repeat it |
| your effect throws | It ends with that exception, and the push is already sent |
| you cancel before the answer comes | It ends with an `OperationCanceledException`. If the push was already on its way, it may still arrive, and your effect gets no answer |
| you cancel after the answer came | Your effect still runs to its end, and then the chain ends with an `OperationCanceledException` |

Your effect gets no token that cancels it, so it needs a time limit of its own, such as the timeout of your database. Without one, an effect that hangs also keeps your app from stopping until the host gives up.

In a test, pass an `IMessaging` of your own that sends nothing. The [README of Pushkin](https://www.nuget.org/packages/Pushkin) explains the parts of a push.
