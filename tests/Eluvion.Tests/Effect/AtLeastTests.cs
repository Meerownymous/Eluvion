using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class AtLeastTests
{
    [Fact]
    public async Task ActsThroughTheMetReactionAtTheBound()
    {
        var acted = new List<string>();
        await new AtLeast<int>(
            2,
            new InOrder<IEnumerable<int>>(acted, "met"),
            new InOrder<IEnumerable<int>>(acted, "short")
        )
            .Act([1, 2]);
        Assert.Equal(["met"], acted);
    }

    [Fact]
    public async Task ActsThroughTheShortReactionBelowTheBound()
    {
        var acted = new List<string>();
        await new AtLeast<int>(
            2,
            new InOrder<IEnumerable<int>>(acted, "met"),
            new InOrder<IEnumerable<int>>(acted, "short")
        )
            .Act([1]);
        Assert.Equal(["short"], acted);
    }

    [Fact]
    public async Task HandsTheValuesOnToTheReactionThatRan()
    {
        var collected = new List<int>();
        await new AtLeast<int>(
            1,
            new AsEffect<IEnumerable<int>>(collected.AddRange),
            new AsEffect<IEnumerable<int>>(_ => { })
        )
            .Act([1, 2]);
        Assert.Equal([1, 2], collected);
    }

    [Fact]
    public async Task WalksTheValuesOnlyOnce()
    {
        var walked = 0;
        await new AtLeast<int>(
            1,
            new AsEffect<IEnumerable<int>>(values => values.ToList()),
            new AsEffect<IEnumerable<int>>(_ => { })
        )
            .Act(
                new List<int> { 1, 2 }
                    .Select(value => { walked++; return value; })
            );
        Assert.Equal(2, walked);
    }

    [Fact]
    public async Task TakesAnEmptyFlowAsShort()
    {
        var acted = new List<string>();
        await new AsSeed<IEnumerable<int>>(new List<int>())
            .Spread()
            .Drained()
            .AtLeast(
                1,
                new InOrder<IEnumerable<int>>(acted, "met"),
                new InOrder<IEnumerable<int>>(acted, "short")
            )
            .Yield();
        Assert.Equal(["short"], acted);
    }

    [Fact]
    public async Task LetsTheValuesTravelOnUnchanged() =>
        Assert.Equal(
            [1, 2],
            await new AsSeed<IEnumerable<int>>(new List<int> { 1, 2 })
                .AtLeast(
                    1,
                    new AsEffect<IEnumerable<int>>(_ => { }),
                    new AsEffect<IEnumerable<int>>(_ => { })
                )
                .Yield()
        );

    [Fact]
    public async Task BreaksTheRunWhereTheShortReactionThrows() => await
        Assert.ThrowsAsync<InvalidOperationException>(() =>
            new AsSeed<IEnumerable<int>>(new List<int>())
                .AtLeast(
                    1,
                    new AsEffect<IEnumerable<int>>(_ => { }),
                    new Broken<IEnumerable<int>>(
                        new InvalidOperationException("nothing found")
                    )
                )
                .Yield()
        );

    [Fact]
    public async Task CarriesOnWhereTheShortReactionOnlyNotes()
    {
        var noted = new List<string>();
        await new AsSeed<IEnumerable<int>>(new List<int>())
            .AtLeast(
                1,
                new AsEffect<IEnumerable<int>>(_ => { }),
                new InOrder<IEnumerable<int>>(noted, "nothing found")
            )
            .Yield();
        Assert.Equal(["nothing found"], noted);
    }

    [Fact]
    public void CountsNothingWhileTheChainIsBuilt()
    {
        var walked = 0;
        new AsSeed<IEnumerable<int>>(
            new List<int> { 1 }
                .Select(value => { walked++; return value; })
        )
            .AtLeast(
                1,
                new AsEffect<IEnumerable<int>>(_ => { }),
                new AsEffect<IEnumerable<int>>(_ => { })
            );
        Assert.Equal(0, walked);
    }
}
