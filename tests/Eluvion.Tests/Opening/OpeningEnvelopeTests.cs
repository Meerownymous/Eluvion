using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Tests.Opening;

public sealed class OpeningEnvelopeTests
{
    [Fact]
    public void OpensOnTheOrigin()
    {
        var origin = new AsSeed<int>(4);
        Assert.Same(
            origin,
            new ExtendingOpening<int>()
                .Opened(origin, new Unextending())
                .Origin
        );
    }

    [Fact]
    public void ExtendsItsStepsTheWayTheChainDoes()
    {
        var extending = new Unextending();
        Assert.Same(
            extending,
            new ExtendingOpening<int>()
                .Opened(new AsSeed<int>(4), extending)
                .Extending
        );
    }
}
