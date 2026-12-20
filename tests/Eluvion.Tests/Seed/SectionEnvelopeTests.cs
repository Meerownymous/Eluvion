using Eluvion.Craft;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class SectionEnvelopeTests
{
    [Fact]
    public async Task Settled_YieldsTheOutcomeOfTheWrappedSection() =>
        Assert.Equal(
            "3",
            await new NumberSection(3)
                .Settled(
                    new AsCraft<int, string>(number => number.ToString())
                ).Yield()
        );

    [Fact]
    public async Task Craft_TransformsTheValue() =>
        Assert.Equal(
            "6",
            await new NumberSection(3)
                .Craft(new Doubled())
                .Settled(
                    new AsCraft<int, string>(number => number.ToString())
                ).Yield()
        );

    [Fact]
    public async Task Effect_ActsOnTheValue()
    {
        var seen = new List<int>();
        await new NumberSection(3)
            .Effect(
                new InList<int>(seen)
            ).Settled(
                new AsCraft<int, string>(_ => "positive")
            ).Yield();
        Assert.Equal([3], seen);
    }

    [Fact]
    public async Task Trigger_Fires()
    {
        var lines = new List<string>();
        await new NumberSection(3)
            .Trigger(
                new Rung(lines, "rung")
            ).Settled(
                new AsCraft<int, string>(_ => "positive")
            ).Yield();
        Assert.Equal(["rung"], lines);
    }
}
