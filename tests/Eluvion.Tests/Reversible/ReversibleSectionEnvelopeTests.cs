using Eluvion.Craft;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReversibleSectionEnvelopeTests
{
    [Fact]
    public async Task Settled_CarriesTheValueOfTheWrappedSection() =>
        Assert.Equal(
            "3",
            await new BookedSection(3, new List<string>())
                .Settled()
                .Settled(
                    new AsCraft<int, string>(number => number.ToString())
                ).Yield()
        );

    [Fact]
    public async Task Craft_TransformsTheValue() =>
        Assert.Equal(
            "6",
            await new BookedSection(3, new List<string>())
                .Craft(new Doubled())
                .Settled()
                .Settled(
                    new AsCraft<int, string>(number => number.ToString())
                ).Yield()
        );

    [Fact]
    public async Task Effect_FollowsTheStepsOfTheWrappedSection()
    {
        var ledger = new List<string>();
        await new BookedSection(3, ledger)
            .Effect(
                new InOrder<int>(ledger, "report")
            ).Settled()
            .Settled(
                new AsCraft<int, string>(number => number.ToString())
            ).Yield();
        Assert.Equal(["book", "report"], ledger);
    }

    [Fact]
    public async Task Effect_IsTakenBackBeforeTheStepsOfTheWrappedSection()
    {
        var ledger = new List<string>();
        await Record.ExceptionAsync(() =>
            new BookedSection(3, ledger)
                .Effect(
                    new InOrder<int>(ledger, "pay"),
                    new InOrder<int>(ledger, "refund")
                ).Effect(
                    new Broken<int>(
                        new SectionBroke("report")
                    )
                ).Settled()
                .Settled(
                    new AsCraft<int, string>(number => number.ToString())
                ).Yield()
        );
        Assert.Equal(["book", "pay", "refund", "unbook"], ledger);
    }
}
