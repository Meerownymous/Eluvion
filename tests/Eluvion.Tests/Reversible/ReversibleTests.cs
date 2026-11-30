using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Flow;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReversibleTests
{
    private readonly List<ReversalFailure<int>> reported = [];

    private IEffect<ReversalFailure<int>> Reporting() =>
        new AsEffect<ReversalFailure<int>>(reported.Add);

    private static IEffect<T> Noting<T>(List<string> order, string note) =>
        new AsEffect<T>((Action<T>)(_ => order.Add(note)));

    private static IEffect<T> Noting<T>(List<string> order, Func<T, string> note) =>
        new AsEffect<T>((Action<T>)(value => order.Add(note(value))));

    private static IEffect<T> Failing<T>(Exception cause) =>
        new AsEffect<T>((Action<T>)(_ => throw cause));

    [Fact]
    public async Task Settled_FiresEffectsInOrder()
    {
        var order = new List<string>();
        await new AsReversible<int>(Reporting())
            .Effect(new AsEffect<int>(_ => order.Add("first")))
            .Effect(new AsEffect<int>(_ => order.Add("second")))
            .Settled()
            .Yield(0);
        Assert.Equal(["first", "second"], order);
        Assert.Empty(reported);
    }

    [Fact]
    public async Task Settled_RunsReversalsInReverseOrderUpToAndIncludingTheFailingStep()
    {
        var order = new List<string>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, "reserve"), Noting<int>(order, "undo reserve"))
                .Effect(Noting<int>(order, "charge"), Noting<int>(order, "undo charge"))
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Settled()
                .Yield(0));
        Assert.Equal(
            ["reserve", "charge", "undo store", "undo charge", "undo reserve"],
            order
        );
        Assert.Empty(reported);
    }

    [Fact]
    public async Task Trigger_FiresInPlaceAndHasNothingToTakeBack()
    {
        var order = new List<string>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, "charge"), Noting<int>(order, "undo charge"))
                .Trigger(new AsTrigger(() => order.Add("announce")))
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Settled()
                .Yield(0));
        Assert.Equal(["charge", "announce", "undo store", "undo charge"], order);
        Assert.Empty(reported);
    }

    [Fact]
    public async Task Settled_LeavesStepsAfterTheBreakUnrun()
    {
        var order = new List<string>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Effect(Noting<int>(order, "notify"), Noting<int>(order, "undo notify"))
                .Craft(new AsCraft<int, int>(value =>
                {
                    order.Add("crafted");
                    return value;
                }))
                .Settled()
                .Yield(0));
        Assert.Equal(["undo store"], order);
    }

    [Fact]
    public async Task Settled_SkipsAnEffectGivenNoReversal()
    {
        var order = new List<string>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, "reserve"), Noting<int>(order, "undo reserve"))
                .Effect(Noting<int>(order, "index"))
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Settled()
                .Yield(0));
        Assert.Equal(["reserve", "index", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_KeepsWhatAKeptReversalStandsFor()
    {
        var order = new List<string>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, "reserve"), Noting<int>(order, "undo reserve"))
                .Effect(Noting<int>(order, "audit"), new Kept<int>())
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Settled()
                .Yield(0));
        Assert.Equal(["reserve", "audit", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_PropagatesTheOriginalFailureUnchanged()
    {
        var order = new List<string>();
        var cause = new SectionBroke("store");
        Assert.Same(
            cause,
            await Assert.ThrowsAsync<SectionBroke>(() =>
                new AsReversible<int>(Reporting())
                    .Effect(Noting<int>(order, "reserve"), Noting<int>(order, "undo reserve"))
                    .Effect(Failing<int>(cause), Noting<int>(order, "undo store"))
                    .Settled()
                    .Yield(0))
        );
        Assert.Equal(["reserve", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_ReportsEveryFailedReversalAndUnwindsOn()
    {
        var order = new List<string>();
        var reserveBroke = new SectionBroke("undo reserve");
        var chargeBroke = new SectionBroke("undo charge");
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, "reserve"), Failing<int>(reserveBroke))
                .Effect(Noting<int>(order, "charge"), Failing<int>(chargeBroke))
                .Effect(Noting<int>(order, "audit"), Noting<int>(order, "undo audit"))
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Settled()
                .Yield(42));
        Assert.Equal(["reserve", "charge", "audit", "undo store", "undo audit"], order);
        Assert.Equal([chargeBroke, reserveBroke], reported.Select(failure => failure.Cause));
        Assert.Equal([42, 42], reported.Select(failure => failure.Origin));
    }

    [Fact]
    public async Task Settled_UnwindsOnThoughTheFailureEffectThrows()
    {
        var order = new List<string>();
        var cause = new SectionBroke("store");
        Assert.Same(
            cause,
            await Assert.ThrowsAsync<SectionBroke>(() =>
                new AsReversible<int>(Failing<ReversalFailure<int>>(new SectionBroke("report")))
                    .Effect(Noting<int>(order, "reserve"), Noting<int>(order, "undo reserve"))
                    .Effect(Noting<int>(order, "charge"), Failing<int>(new SectionBroke("undo charge")))
                    .Effect(Failing<int>(cause), Noting<int>(order, "undo store"))
                    .Settled()
                    .Yield(0))
        );
        Assert.Equal(["reserve", "charge", "undo store", "undo reserve"], order);
    }

    [Fact]
    public async Task Settled_CraftsTheValueOnTheWayForward()
        => Assert.Equal("84", await new AsReversible<int>(Reporting())
            .Craft(new AsCraft<int, int>(value => value * 2))
            .Craft(new AsCraft<int, string>(value => value.ToString()))
            .Settled()
            .Yield(42));

    [Fact]
    public async Task Settled_UnwindsAcrossACraftedType()
    {
        var order = new List<string>();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, value => $"reserve {value}"), Noting<int>(order, value => $"undo reserve {value}"))
                .Craft(new AsCraft<int, string>(value => $"order-{value}"))
                .Effect(Noting<string>(order, value => $"store {value}"), Noting<string>(order, value => $"undo store {value}"))
                .Effect(Failing<string>(new InvalidOperationException("publish")), Noting<string>(order, "undo publish"))
                .Settled()
                .Yield(7));
        Assert.Equal(
            ["reserve 7", "store order-7", "undo publish", "undo store order-7", "undo reserve 7"],
            order
        );
    }

    [Fact]
    public async Task Settled_YieldsTheSameValueOnEveryRun()
    {
        var section = new AsReversible<int>(Reporting())
            .Craft(new AsCraft<int, int>(value => value + 1))
            .Settled();
        Assert.Equal((43, 43), (await section.Yield(42), await section.Yield(42)));
    }

    [Fact]
    public async Task Settled_UnwindsAfreshOnEveryRun()
    {
        var order = new List<string>();
        var section =
            new AsReversible<int>(Reporting())
                .Effect(Noting<int>(order, "reserve"), Failing<int>(new SectionBroke("undo reserve")))
                .Effect(Failing<int>(new InvalidOperationException("store")), Noting<int>(order, "undo store"))
                .Settled();
        await Assert.ThrowsAsync<InvalidOperationException>(() => section.Yield(0));
        var first = order.ToList();
        var firstReports = reported.Count;
        order.Clear();
        reported.Clear();
        await Assert.ThrowsAsync<InvalidOperationException>(() => section.Yield(0));
        Assert.Equal(first, order);
        Assert.Equal((1, 1), (firstReports, reported.Count));
    }

    [Fact]
    public async Task Settled_ScopesPerValueInAFlow()
    {
        var order = new List<string>();
        var section =
            new AsReversible<int>(Reporting())
                .Effect(
                    Noting<int>(order, value => $"reserve {value}"),
                    Noting<int>(order, value => $"undo reserve {value}")
                )
                .Effect(new AsEffect<int>((Action<int>)(value =>
                {
                    order.Add($"store {value}");
                    if (value == 2) throw new InvalidOperationException("store");
                })))
                .Settled();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new Drained<int>(new AsFlow<int>(new AsAsync<int>([1, 2, 3])).Craft(section)).Yield());
        Assert.Equal(
            ["reserve 1", "store 1", "reserve 2", "store 2", "undo reserve 2"],
            order
        );
        Assert.Empty(reported);
    }

    private sealed class SectionBroke(string message) : Exception(message);
}
