using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class RetryingTests
{
    [Fact]
    public async Task ActsAgainWhereTheEffectThrows()
    {
        var taken = new List<int>();
        await new Retrying<int>(
            new CraftAsEffect<int, int>(new AfterFailures(2, taken)),
            3
        ).Act(7);
        Assert.Equal([7, 7, 7], taken);
    }

    [Fact]
    public async Task ThrowsOnTheFailureOfTheLastAttempt() => await
        Assert.ThrowsAsync<SectionBroke>(() =>
            new Retrying<int>(
                new Broken<int>(new SectionBroke("down")),
                3
            ).Act(7)
        );
}
