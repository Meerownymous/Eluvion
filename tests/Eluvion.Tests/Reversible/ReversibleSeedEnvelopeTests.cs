using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReversibleSeedEnvelopeTests
{
    [Fact]
    public async Task Settled_YieldsTheValueOfTheWrappedSection() =>
        Assert.Equal(
            3,
            await new BookedSeed(3, new List<string>())
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task Craft_TransformsTheValue() =>
        Assert.Equal(
            6,
            await new BookedSeed(3, new List<string>())
                .Craft(new Doubled())
                .Settled()
                .Yield()
        );

    [Fact]
    public async Task Effect_FollowsTheStepsOfTheWrappedSection()
    {
        var ledger = new List<string>();
        await new BookedSeed(3, ledger)
            .Effect(
                new InOrder<int>(ledger, "report")
            ).Settled()
            .Yield();
        Assert.Equal(["book", "report"], ledger);
    }

    [Fact]
    public async Task Effect_IsTakenBackBeforeTheStepsOfTheWrappedSection()
    {
        var ledger = new List<string>();
        await Record.ExceptionAsync(() =>
            new BookedSeed(3, ledger)
                .Effect(
                    new InOrder<int>(ledger, "pay"),
                    new InOrder<int>(ledger, "refund")
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("report")
                    )
                ).Settled()
                .Yield()
        );
        Assert.Equal(["book", "pay", "refund", "unbook"], ledger);
    }
}
