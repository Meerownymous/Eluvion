using Eluvion.Craft;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReversibleSectionTests
{
    [Fact]
    public async Task Settled_LetsTheWritesActWhereNoRefusalAnswers()
    {
        var order = new List<string>();
        await new AsSeed<int>(3)
            .VerifiedAgainst(new Negative())
            .Reversible(new Kept<ReversalFailure<int>>())
            .Effect(
                new InOrder<int>(order, "reserve"),
                new InOrder<int>(order, "release")
            ).Effect(
                new InOrder<int>(order, "store"),
                new InOrder<int>(order, "remove")
            ).Settled()
            .Craft(
                new AsCraft<int, string>(_ => "positive")
            ).Settled()
            .Yield();
        Assert.Equal(["reserve", "store"], order);
    }

    [Fact]
    public async Task Settled_LetsNoWriteActWhereARefusalAnswers()
    {
        var order = new List<string>();
        await new AsSeed<int>(-3)
            .VerifiedAgainst(new Negative())
            .Reversible(new Kept<ReversalFailure<int>>())
            .Effect(
                new InOrder<int>(order, "reserve"),
                new InOrder<int>(order, "release")
            ).Settled()
            .Craft(
                new AsCraft<int, string>(_ => "positive")
            ).Settled()
            .Yield();
        Assert.Empty(order);
    }

    [Fact]
    public async Task Settled_TakesBackTheWritesBackwardsWhereOneFails()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "release")
                ).Effect(
                    new InOrder<int>(order, "store"),
                    new InOrder<int>(order, "remove")
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("publish")
                    ),
                    new Kept<int>()
                ).Settled()
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                ).Settled()
                .Yield()
        );
        Assert.Equal(["reserve", "store", "remove", "release"], order);
    }

    [Fact]
    public async Task Settled_ThrowsTheFailureOfTheWriteOnwards() => await
        Assert.ThrowsAsync<SectionBroke>(() =>
            new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                ).Settled()
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task Reversible_ReportsFailedReversalsToTheGivenEffect()
    {
        var reported = new List<ReversalFailure<int>>();
        await Record.ExceptionAsync(() =>
            new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Reversible(
                    new InList<ReversalFailure<int>>(reported)
                ).Effect(
                    new Kept<int>(),
                    new Broken<int>(
                        new SectionBroke("release")
                    )
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                ).Settled()
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                ).Settled()
                .Yield()
        );
        Assert.Equal(
            [3],
            reported.Select(failure => failure.Origin)
        );
    }

    [Fact]
    public async Task Effect_WithoutAReversalHasNothingToTakeBack()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "release")
                ).Effect(
                    new InOrder<int>(order, "log")
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                ).Settled()
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                ).Settled()
                .Yield()
        );
        Assert.Equal(["reserve", "log", "release"], order);
    }

    [Fact]
    public async Task Craft_TurnsTheValueInsideTheSection() =>
        Assert.Equal(
            "6",
            await new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Reversible(new Kept<ReversalFailure<int>>())
                .Craft(new Doubled())
                .Settled()
                .Craft(
                    new AsCraft<int, string>(number => number.ToString())
                ).Settled()
                .Yield()
        );

    [Fact]
    public async Task Trigger_FiresInPlaceAndHasNothingToTakeBack()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsSeed<int>(3)
                .VerifiedAgainst(new Negative())
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "release")
                ).Trigger(
                    new WrittenLine(order, "announce")
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                ).Settled()
                .Craft(
                    new AsCraft<int, string>(_ => "positive")
                ).Settled()
                .Yield()
        );
        Assert.Equal(["reserve", "announce", "release"], order);
    }
}
