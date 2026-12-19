using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class VerifiedTests
{
    [Fact]
    public async Task YieldsWhatTheStepsMakeWhereNoRefusalAnswers() =>
        Assert.Equal(
            "positive",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task YieldsTheRefusalThatAnswers() =>
        Assert.Equal(
            "negative",
            await new AsSeed<int>(-3)
                .VerifiedAgainst(new Negative())
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task RunsNoStepWhereARefusalAnswers()
    {
        var acted = 0;
        await new AsSeed<int>(-3)
            .VerifiedAgainst(new Negative())
            .Effect(
                new AsEffect<int>(_ => acted++)
            )
            .Craft(
                new AsCraft<int, string>(_ => "positive")
            )
            .Settled()
            .Yield();
        Assert.Equal(0, acted);
    }

    [Fact]
    public async Task RunsTheStepsInTheirOrder() =>
        Assert.Equal(
            "7",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Craft(
                    new AsCraft<int, int>(number => number * 2)
                )
                .Craft(
                    new AsCraft<int, int>(number => number + 1)
                )
                .Settled(
                    new AsCraft<int, string>(number => number.ToString())
                )
                .Yield()
        );

    [Fact]
    public async Task AsksTheRefusalsInTheirOrder() =>
        Assert.Equal(
            "zero",
            await new AsSeed<int>(0)
                .VerifiedAgainst(
                    new AsCase<int, string>(number => number == 0, _ => "zero"),
                    new AsCase<int, string>(number => number < 1, _ => "below one")
                )
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task VerifiesAfterACraft() =>
        Assert.Equal(
            "negative",
            await new AsSeed<int>(3)
                .Craft(
                    new AsCraft<int, int>(number => -number)
                )
                .VerifiedAgainst(new Negative())
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task YieldsTheSeedCaseThatAnswers() =>
        Assert.Equal(
            "refused",
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new Eluvion.Seed.AsCase<string>(() => true, "refused")
                )
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task YieldsWhatTheStepsMakeWhereNoSeedCaseAnswers() =>
        Assert.Equal(
            "positive",
            await new AsSeed<int>(3)
                .VerifiedAgainst(
                    new Eluvion.Seed.AsCase<string>(() => Task.FromResult(false), "refused")
                )
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public void AsksNothingWhileTheChainIsBuilt()
    {
        var asked = 0;
        new AsSeed<int>(1)
            .VerifiedAgainst(
                new AsCase<int, int>(_ => { asked++; return true; }, number => number)
            )
            .Craft(
                new AsCraft<int, int>(number => number)
            )
            .Settled();
        Assert.Equal(0, asked);
    }

    [Fact]
    public async Task IsSettledByTheEnvelopeItIsHandedTo() =>
        Assert.Equal(
            "positive",
            await new Sign(3)
                .Yield()
        );

    [Fact]
    public async Task AnswersInTheEnvelopeItIsHandedTo() =>
        Assert.Equal(
            "negative",
            await new Sign(-3)
                .Yield()
        );
}
