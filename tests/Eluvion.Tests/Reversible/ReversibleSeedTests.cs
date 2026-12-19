using Eluvion.Craft;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReversibleSeedTests
{
    [Fact]
    public async Task Settled_FiresEffectsInOrder()
    {
        var order = new List<string>();
        await 0
            .AsSeed()
            .Reversible(new Kept<ReversalFailure<int>>())
            .Effect(
                new InOrder<int>(order, "reserve")
            )
            .Effect(
                new InOrder<int>(order, "charge")
            )
            .Settled()
            .Yield();
        Assert.Equal(["reserve", "charge"], order);
    }

    [Fact]
    public async Task Trigger_FiresInPlaceAndHasNothingToTakeBack()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            0
                .AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "charge"),
                    new InOrder<int>(order, "undo charge")
                )
                .Trigger(
                    new AsTrigger(() => order.Add("announce"))
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled()
                .Yield()
        );
        Assert.Equal(["charge", "announce", "undo store", "undo charge"], order);
    }

    [Fact]
    public async Task Settled_CraftsTheValueOnTheWayForward() =>
        Assert.Equal(
            "84",
            await 42
                .AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Craft(
                    new AsCraft<int, int>(value => value * 2)
                )
                .Craft(
                    new AsCraft<int, string>(value => value.ToString())
                )
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task Settled_CarriesTheChainOnWhereTheSectionEnded()
    {
        var order = new List<string>();
        await 0
            .AsSeed()
            .Reversible(new Kept<ReversalFailure<int>>())
            .Effect(
                new InOrder<int>(order, "store"),
                new InOrder<int>(order, "undo store")
            )
            .Settled()
            .Trigger(
                new AsTrigger(() => order.Add("announce"))
            )
            .Yield();
        Assert.Equal(["store", "announce"], order);
    }

    [Fact]
    public async Task Settled_LeavesTheStepsAfterTheSectionUnrunWhenItUnwinds()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            0
                .AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "store"),
                    new InOrder<int>(order, "undo store")
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("charge")
                    ),
                    new Kept<int>()
                )
                .Settled()
                .Trigger(
                    new AsTrigger(() => order.Add("announce"))
                )
                .Yield()
        );
        Assert.Equal(["store", "undo store"], order);
    }

    [Fact]
    public async Task Reversible_ReportsFailedReversalsToTheGivenEffect()
    {
        var reported = new List<ReversalFailure<int>>();
        await Record.ExceptionAsync(() =>
            42
                .AsSeed()
                .Reversible(
                    new InList<ReversalFailure<int>>(reported)
                )
                .Effect(
                    new Kept<int>(),
                    new Broken<int>(
                        new SectionBroke("undo reserve")
                    )
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                )
                .Settled()
                .Yield()
        );
        Assert.Equal(
            [42],
            reported.Select(failure => failure.Origin)
        );
    }

    [Fact]
    public async Task Settled_UnwindsAsTheObjectSpellingDoes()
    {
        var chained = new List<string>();
        var nested = new List<string>();
        await Record.ExceptionAsync(() =>
            7
                .AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(chained, "reserve"),
                    new InOrder<int>(chained, "undo reserve")
                )
                .Craft(
                    new AsCraft<int, string>(value => $"order-{value}")
                )
                .Effect(
                    new InOrder<string>(chained, "store"),
                    new InOrder<string>(chained, "undo store")
                )
                .Effect(
                    new Broken<string>(
                        new SectionBroke("publish")
                    ),
                    new Kept<string>()
                )
                .Settled()
                .Yield()
        );
        await Record.ExceptionAsync(() =>
            7
                .AsSeed()
                .Craft(
                    new AsReversible<int>(new Kept<ReversalFailure<int>>())
                        .Effect(
                            new InOrder<int>(nested, "reserve"),
                            new InOrder<int>(nested, "undo reserve")
                        )
                        .Craft(
                            new AsCraft<int, string>(value => $"order-{value}")
                        )
                        .Effect(
                            new InOrder<string>(nested, "store"),
                            new InOrder<string>(nested, "undo store")
                        )
                        .Effect(
                            new Broken<string>(
                                new SectionBroke("publish")
                            ),
                            new Kept<string>()
                        )
                        .Settled()
                )
                .Yield()
        );
        Assert.Equal(nested, chained);
    }

    [Fact]
    public async Task Settled_ReportsFailedReversalsAsTheObjectSpellingDoes()
    {
        var chained = new List<ReversalFailure<int>>();
        var nested = new List<ReversalFailure<int>>();
        await Record.ExceptionAsync(() =>
            7
                .AsSeed()
                .Reversible(
                    new InList<ReversalFailure<int>>(chained)
                )
                .Effect(
                    new Kept<int>(),
                    new Broken<int>(
                        new SectionBroke("undo reserve")
                    )
                )
                .Effect(
                    new Kept<int>(),
                    new Broken<int>(
                        new SectionBroke("undo charge")
                    )
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                )
                .Settled()
                .Yield()
        );
        await Record.ExceptionAsync(() =>
            7
                .AsSeed()
                .Craft(
                    new AsReversible<int>(
                        new InList<ReversalFailure<int>>(nested)
                    )
                        .Effect(
                            new Kept<int>(),
                            new Broken<int>(
                                new SectionBroke("undo reserve")
                            )
                        )
                        .Effect(
                            new Kept<int>(),
                            new Broken<int>(
                                new SectionBroke("undo charge")
                            )
                        )
                        .Effect(
                            new Broken<int>(
                                new SectionBroke("store")
                            ),
                            new Kept<int>()
                        )
                        .Settled()
                )
                .Yield()
        );
        Assert.Equal(
            nested.Select(failure => (failure.Origin, failure.Cause.Message)),
            chained.Select(failure => (failure.Origin, failure.Cause.Message))
        );
    }
}
