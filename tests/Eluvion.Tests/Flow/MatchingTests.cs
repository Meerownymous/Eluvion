using Eluvion.Effect;
using Eluvion.Fact;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Flow;

public sealed class MatchingTests
{
    [Fact]
    public async Task SpawnsEveryValueTheFactHoldsFor() =>
        Assert.Equal(
            [2, 4],
            await new Drained<int>(
                new AsFlow<int>(
                    new AsAsync<int>([1, 2, 3, 4])
                )
                    .Matching(number => number % 2 == 0)
            )
                .Yield()
        );

    [Fact]
    public async Task TakesAFactObjectWithoutACastAtTheCallSite() =>
        Assert.Equal(
            [1, 2],
            await new Drained<int>(
                new AsFlow<int>(
                    new AsAsync<int>([-1, 1, 0, 2])
                )
                    .Matching(new Positive())
            )
                .Yield()
        );

    [Fact]
    public async Task SpawnsNothingWhereTheFactHoldsForNoValue() =>
        Assert.Empty(
            await new Drained<int>(
                new AsFlow<int>(
                    new AsAsync<int>([1, 2, 3])
                )
                    .Matching(number => number > 3)
            )
                .Yield()
        );

    [Fact]
    public async Task AsksNoFactBeyondTheValueTheChainTookFirst()
    {
        var asked = new List<int>();
        await new FirstOf<int>(
            new AsFlow<int>(
                new AsAsync<int>([1, 2, 3])
            )
                .Matching(
                    new AsFact<int>(number => { asked.Add(number); return true; })
                )
        )
            .Yield();
        Assert.Equal([1], asked);
    }

    [Fact]
    public async Task AsksTheFactOncePerSpawnedValue()
    {
        var asked = new List<int>();
        await new Drained<int>(
            new AsFlow<int>(
                new AsAsync<int>([1, 2, 3])
            )
                .Matching(
                    new AsFact<int>(number => { asked.Add(number); return false; })
                )
        )
            .Yield();
        Assert.Equal([1, 2, 3], asked);
    }

    [Fact]
    public async Task LetsALaterStepActOnTheMatchingValuesOnly()
    {
        var seen = new List<int>();
        await new Drained<int>(
            new Spread<int>(
                new AsSeed<IEnumerable<int>>(new List<int> { 1, 2, 3, 4 })
            )
                .Matching(number => number % 2 == 0)
                .Effect(
                    new AsEffect<int>(seen.Add)
                )
        )
            .Yield();
        Assert.Equal([2, 4], seen);
    }
}
