using Eluvion.Tests.Examples;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Tests.UseCase;

public sealed class UseCaseEnvelopeTests
{
    [Fact]
    public async Task Yield_GivesWhatItsChainEndsIn() =>
        Assert.Equal(
            6,
            await new NumberDoubling(3)
                .Yield()
        );

    [Fact]
    public async Task Yield_GivesTheRefusalThatAnswersInItsSection() =>
        Assert.Equal(
            "negative",
            await new NumberSigning(-3)
                .Yield()
        );

    [Fact]
    public async Task Yield_IsNotedAsADeedOfTheUseCaseItself()
    {
        var passages = new List<Passage>();
        var doubling = new NumberDoubling(3);
        using (Watching.Over(
            new InList<Passage>(passages)
        ))
            await doubling.Yield();
        Assert.Same(doubling, passages.Last().Step);
    }
}
