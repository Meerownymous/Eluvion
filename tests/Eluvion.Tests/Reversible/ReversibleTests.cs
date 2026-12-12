using Eluvion.Craft;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Tests.Flow;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReversibleTests
{
    [Fact]
    public async Task Settled_FiresEffectsInOrder()
    {
        var order = new List<string>();
        await new AsReversible<int>(new Kept<ReversalFailure<int>>())
            .Effect(
                new InOrder<int>(order, "reserve")
            )
            .Effect(
                new InOrder<int>(order, "charge")
            )
            .Settled()
            .Yield(0);
        Assert.Equal(["reserve", "charge"], order);
    }

    [Fact]
    public async Task Settled_RunsReversalsInReverseOrderUpToAndIncludingTheFailingStep()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Effect(
                    new InOrder<int>(order, "charge"),
                    new InOrder<int>(order, "undo charge")
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["reserve", "charge", "undo store", "undo charge", "undo reserve"], order);
    }

    [Fact]
    public async Task Trigger_FiresInPlaceAndHasNothingToTakeBack()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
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
                .Yield(0)
        );
        Assert.Equal(["charge", "announce", "undo store", "undo charge"], order);
    }

    [Fact]
    public async Task Settled_LeavesStepsAfterTheBreakUnrun()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Effect(
                    new InOrder<int>(order, "notify"),
                    new InOrder<int>(order, "undo notify")
                )
                .Craft(
                    new AsCraft<int, int>(value => value)
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["undo store"], order);
    }

    [Fact]
    public async Task Settled_SkipsAnEffectGivenNoReversal()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Effect(
                    new InOrder<int>(order, "index")
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["reserve", "index", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_KeepsWhatAKeptReversalStandsFor()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Effect(
                    new InOrder<int>(order, "audit"),
                    new Kept<int>()
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["reserve", "audit", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_PropagatesTheOriginalFailureUnchanged()
    {
        var cause = new SectionBroke("store");
        Assert.Same(
            cause,
            await Record.ExceptionAsync(() =>
                new AsReversible<int>(new Kept<ReversalFailure<int>>())
                    .Effect(new Kept<int>(), new Kept<int>())
                    .Effect(
                        new Broken<int>(cause),
                        new Kept<int>()
                    )
                    .Settled()
                    .Yield(0)
            )
        );
    }

    [Fact]
    public async Task Settled_UnwindsOnPastAFailedReversal()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Effect(
                    new InOrder<int>(order, "charge"),
                    new Broken<int>(
                        new SectionBroke("undo charge")
                    )
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["reserve", "charge", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_ReportsTheCauseOfEveryFailedReversal()
    {
        var reported = new List<ReversalFailure<int>>();
        var chargeBroke = new SectionBroke("undo charge");
        var reserveBroke = new SectionBroke("undo reserve");
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(
                new InList<ReversalFailure<int>>(reported)
            )
                .Effect(
                    new Kept<int>(),
                    new Broken<int>(reserveBroke)
                )
                .Effect(
                    new Kept<int>(),
                    new Broken<int>(chargeBroke)
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(
            [chargeBroke, reserveBroke],
            reported.Select(failure => failure.Cause)
        );
    }

    [Fact]
    public async Task Settled_ReportsTheValueTheSectionWasEnteredWith()
    {
        var reported = new List<ReversalFailure<int>>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(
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
                .Yield(42)
        );
        Assert.Equal(
            [42],
            reported.Select(failure => failure.Origin)
        );
    }

    [Fact]
    public async Task Settled_ReportsNothingWhenEveryReversalHolds()
    {
        var reported = new List<ReversalFailure<int>>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(
                new InList<ReversalFailure<int>>(reported)
            )
                .Effect(new Kept<int>(), new Kept<int>())
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                )
                .Settled()
                .Yield(0)
        );
        Assert.Empty(reported);
    }

    [Fact]
    public async Task Settled_UnwindsOnThoughTheFailureEffectThrows()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(
                new Broken<ReversalFailure<int>>(
                    new SectionBroke("report")
                )
            )
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Effect(
                    new InOrder<int>(order, "charge"),
                    new Broken<int>(
                        new SectionBroke("undo charge")
                    )
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["reserve", "charge", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_CraftsTheValueOnTheWayForward() =>
        Assert.Equal(
            "84",
            await new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Craft(
                    new AsCraft<int, int>(value => value * 2)
                )
                .Craft(
                    new AsCraft<int, string>(value => value.ToString())
                )
                .Settled()
                .Yield(42)
        );

    [Fact]
    public async Task Settled_UnwindsAcrossACraftedType()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, value => $"reserve {value}"),
                    new InOrder<int>(order, value => $"undo reserve {value}")
                )
                .Craft(
                    new AsCraft<int, string>(value => $"order-{value}")
                )
                .Effect(
                    new InOrder<string>(order, value => $"store {value}"),
                    new InOrder<string>(order, value => $"undo store {value}")
                )
                .Effect(
                    new Broken<string>(
                        new SectionBroke("publish")
                    ),
                    new Kept<string>()
                )
                .Settled()
                .Yield(7)
        );
        Assert.Equal(
            ["reserve 7", "store order-7", "undo store order-7", "undo reserve 7"],
            order
        );
    }

    [Fact]
    public async Task Settled_BreaksTheSectionWhenACraftThrows()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Craft(
                    new AsCraft<int, string>(
                        new Func<int, string>(_ => throw new SectionBroke("craft"))
                    )
                )
                .Settled()
                .Yield(0)
        );
        Assert.Equal(["reserve", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_YieldsTheSameValueOnEveryRun()
    {
        var section = new AsReversible<int>(new Kept<ReversalFailure<int>>())
            .Craft(
                new AsCraft<int, int>(value => value + 1)
            )
            .Settled();
        Assert.Equal(
            (43, 43),
            (await section.Yield(42), await section.Yield(42))
        );
    }

    [Fact]
    public async Task Settled_UnwindsAfreshOnEveryRun()
    {
        var order = new List<string>();
        var section =
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, "reserve"),
                    new InOrder<int>(order, "undo reserve")
                )
                .Effect(
                    new Broken<int>(
                        new SectionBroke("store")
                    ),
                    new InOrder<int>(order, "undo store")
                )
                .Settled();
        await Record.ExceptionAsync(() => section.Yield(0));
        await Record.ExceptionAsync(() => section.Yield(0));
        Assert.Equal(
            [
                "reserve", "undo store", "undo reserve",
                "reserve", "undo store", "undo reserve"
            ],
            order
        );
    }

    [Fact]
    public async Task Settled_ScopesPerValueInAFlow()
    {
        var order = new List<string>();
        var section =
            new AsReversible<int>(new Kept<ReversalFailure<int>>())
                .Effect(
                    new InOrder<int>(order, value => $"reserve {value}"),
                    new InOrder<int>(order, value => $"undo reserve {value}")
                )
                .Effect(
                    new InOrder<int>(order, value => $"store {value}")
                )
                .Effect(
                    new BrokenOn<int>(
                        2,
                        new SectionBroke("store")
                    ),
                    new Kept<int>()
                )
                .Settled();
        await Record.ExceptionAsync(() =>
            new Drained<int>(
                new AsFlow<int>(
                    new AsAsync<int>([1, 2, 3])
                )
                    .Craft(section)
            )
                .Yield()
        );
        Assert.Equal(
            ["reserve 1", "store 1", "reserve 2", "store 2", "undo reserve 2"],
            order
        );
    }
}
