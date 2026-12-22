using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class StepDeedTests
{
    [Fact]
    public void TurnsAnEffectIntoWhatItDoes() =>
        Assert.Equal(
            "adds the post it is given to the given index",
            new StepDeed("An effect that adds the post it is given to the given index.", "acts")
                .Str()
        );

    [Fact]
    public void TurnsAValueIntoWhatIsYielded() =>
        Assert.Equal(
            "yields a post written from an authored command",
            new StepDeed("A post written from an authored command.", "yields")
                .Str()
        );

    [Fact]
    public void TurnsAFlowIntoWhatItDoes() =>
        Assert.Equal(
            "spawns every item a seed yielded, one after another",
            new StepDeed("A flow spawning every item a seed yielded, one after another.", "yields")
                .Str()
        );

    [Fact]
    public void TakesTheFallbackWithoutADocComment() =>
        Assert.Equal(
            "acts",
            new StepDeed("", "acts")
                .Str()
        );
}
