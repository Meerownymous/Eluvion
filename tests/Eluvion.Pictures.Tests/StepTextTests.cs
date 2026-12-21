using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class StepTextTests
{
    [Fact]
    public void TurnsAnEffectIntoWhatItDoes() =>
        Assert.Equal(
            "adds the post it is given to the given index",
            new StepText("An effect that adds the post it is given to the given index.", "acts")
                .Text()
        );

    [Fact]
    public void TurnsAValueIntoWhatIsYielded() =>
        Assert.Equal(
            "yields a post written from an authored command",
            new StepText("A post written from an authored command.", "yields")
                .Text()
        );

    [Fact]
    public void TurnsAFlowIntoWhatItDoes() =>
        Assert.Equal(
            "spawns every item a seed yielded, one after another",
            new StepText("A flow spawning every item a seed yielded, one after another.", "yields")
                .Text()
        );

    [Fact]
    public void TakesTheFallbackWithoutADocComment() =>
        Assert.Equal(
            "acts",
            new StepText("", "acts")
                .Text()
        );
}
