using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class StepDescriptionTests
{
    [Fact]
    public void TurnsAnEffectIntoWhatItDoes() =>
        Assert.Equal(
            "adds the post it is given to the given index",
            new StepDescription("An effect that adds the post it is given to the given index.", "acts")
                .Str()
        );

    [Fact]
    public void TurnsAnEffectWithoutArticleIntoWhatItDoes() =>
        Assert.Equal(
            "adds the post to the given index",
            new StepDescription("Effect that adds the post to the given index.", "acts")
                .Str()
        );

    [Fact]
    public void TurnsAValueIntoWhatIsYielded() =>
        Assert.Equal(
            "yields a post written from an authored command",
            new StepDescription("A post written from an authored command.", "yields")
                .Str()
        );

    [Fact]
    public void TurnsAFlowIntoWhatItDoes() =>
        Assert.Equal(
            "spawns every item a seed yielded, one after another",
            new StepDescription("A flow spawning every item a seed yielded, one after another.", "yields")
                .Str()
        );

    [Fact]
    public void TakesTheFallbackWithoutADocComment() =>
        Assert.Equal(
            "acts",
            new StepDescription("", "acts")
                .Str()
        );
}
