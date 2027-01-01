# Eluvion.Pushkin

With this package, a use case of [Eluvion](https://github.com/Meerownymous/Eluvion) sends a push to a phone as one of its steps. [Pushkin](https://www.nuget.org/packages/Pushkin) sends it through Firebase to Android and iOS.

```bash
dotnet add package Eluvion.Pushkin
```

Both libraries come along with it.

## A whole program

As a customer, I want to hear when my order is ready.

The step `SentPush` takes the push and yields what Firebase answers. Save the JSON of your service account as `account.json`, and pass the installation id of the phone as the first argument:

```csharp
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
```

## The answer is the outcome

`SentPush` never turns an answer into an exception:

| Answer | What it means | What you do |
| --- | --- | --- |
| `Accepted` | Firebase took the push | nothing |
| `NoSuchPhone` | Firebase no longer knows the installation id | delete the phone |
| `Failed` | Firebase refused the push or couldn't be reached | wait for `RetryAfter`, then run the use case again with the same wish |

`Failed` is a value and no exception, so `.CraftOrRetry(…)` doesn't repeat it. The program takes the id of the order as the id of the push. A second run with the same wish therefore replaces the push on the phone.

## More about the step

| If you | Then |
| --- | --- |
| cancel the use case | it throws an `OperationCanceledException` |
| test the use case | pass it an `IMessaging` of your own that sends nothing |
| want to know the parts of a push | read the [README of Pushkin](https://www.nuget.org/packages/Pushkin) |
