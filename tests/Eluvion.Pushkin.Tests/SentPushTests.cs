using Eluvion.Pushkin.Tests.Examples;
using OneOf;
using Pushkin;
using Xunit;

namespace Eluvion.Pushkin.Tests;

public sealed class SentPushTests
{
    [Fact]
    public async Task YieldsTheAnswerToThePush() =>
        Assert.Equal<OneOf<Accepted, NoSuchPhone, Failed>>(
            new NoSuchPhone("kitchen"),
            await new SentPush(new EchoingMessaging())
                .Yield(
                    new AddressedPush(
                        "kitchen",
                        new Push(Guid.NewGuid(), "Tea", "Ready", new Dictionary<string, string>(), "orders", DateTimeOffset.MaxValue)
                    )
                )
        );

    [Fact]
    public async Task GivesTheMessagingTheToken()
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await new SentPush(new NotedTokenMessaging(tokens))
            .Yield(
                new AddressedPush(
                    "kitchen",
                    new Push(Guid.NewGuid(), "Tea", "Ready", new Dictionary<string, string>(), "orders", DateTimeOffset.MaxValue)
                ),
                source.Token
            );
        Assert.Equal([source.Token], tokens);
    }
}
