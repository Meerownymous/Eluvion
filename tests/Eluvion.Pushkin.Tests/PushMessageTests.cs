using Eluvion.Effect;
using Eluvion.Pushkin.Tests.Examples;
using Eluvion.Seed;
using OneOf;
using Pushkin;
using Xunit;

namespace Eluvion.Pushkin.Tests;

public sealed class PushMessageTests
{
    [Fact]
    public async Task PassesThePushOn()
    {
        var push = new TeaPush().Value();
        Assert.Same(
            push,
            await new AsSeed<AddressedPush>(push)
                .Effect(
                    new PushMessage(
                        new EchoingMessaging(installationId => new Accepted(installationId)),
                        new AsEffect<AnsweredPush>(_ => { })
                    )
                ).Yield()
        );
    }

    [Theory]
    [ClassData(typeof(EveryAnswer))]
    public async Task GivesEachAnswerWithItsPush(Func<string, OneOf<Accepted, NoSuchPhone, Failed>> installationIdAsAnswer)
    {
        var push = new TeaPush().Value();
        var answeredPushes = new List<AnsweredPush>();
        await new PushMessage(
            new EchoingMessaging(installationIdAsAnswer),
            new AsEffect<AnsweredPush>(answeredPushes.Add)
        ).Act(push);
        Assert.Equal(
            [
                new AnsweredPush(
                    push,
                    installationIdAsAnswer("kitchen")
                )
            ],
            answeredPushes
        );
    }

    [Fact]
    public async Task GivesTheMessagingTheToken()
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await new PushMessage(
            new NotedTokenMessaging(tokens),
            new AsEffect<AnsweredPush>(_ => { })
        ).Act(new TeaPush().Value(), source.Token);
        Assert.Equal([source.Token], tokens);
    }

    [Fact]
    public async Task GivesTheAnswerAfterTheCallerLeft()
    {
        using var source = new CancellationTokenSource();
        var answeredPushes = new List<AnsweredPush>();
        await new PushMessage(
            new EchoingMessaging(installationId =>
            {
                source.Cancel();
                return new Accepted(installationId);
            }),
            new AsEffect<AnsweredPush>(answeredPushes.Add)
        ).Act(new TeaPush().Value(), source.Token);
        Assert.Single(answeredPushes);
    }

    [Fact]
    public async Task GivesTheEffectATokenThatIsNeverCancelled()
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await new PushMessage(
            new EchoingMessaging(installationId => new Accepted(installationId)),
            new AsEffect<AnsweredPush>((_, cancel) =>
            {
                tokens.Add(cancel);
                return Task.CompletedTask;
            })
        ).Act(new TeaPush().Value(), source.Token);
        Assert.Equal([CancellationToken.None], tokens);
    }

    [Fact]
    public Task ThrowsWhereTheEffectFails() =>
        Assert.ThrowsAsync<IOException>(() =>
            new PushMessage(
                new EchoingMessaging(installationId => new Accepted(installationId)),
                new AsEffect<AnsweredPush>(_ => throw new IOException("The disk is full."))
            ).Act(new TeaPush().Value())
        );
}
