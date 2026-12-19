using Eluvion.Effect;
using Eluvion.Fact;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class ValidatedTests
{
    [Fact]
    public async Task LetsTheValueTravelOnUnchangedWhereEveryFactHolds() =>
        Assert.Equal(
            42,
            await new AsSeed<int>(42)
                .Effect(
                    new Validated<int>(number => number > 0, number => number < 100)
                )
                .Yield()
        );

    [Fact]
    public async Task TakesAFactObjectWithoutACastAtTheCallSite() =>
        Assert.Equal(
            42,
            await new AsSeed<int>(42)
                .Effect(
                    new Validated<int>(new Positive())
                )
                .Yield()
        );

    [Fact]
    public async Task BreaksTheRunWhereAFactDoesNotHold() => await
        Assert.ThrowsAsync<UnfulfilledFactException>(() =>
            new AsSeed<int>(0)
                .Effect(
                    new Validated<int>(number => number > 0)
                )
                .Yield()
        );

    [Fact]
    public async Task AsksNoFactAfterTheOneThatDoesNotHold()
    {
        var asked = new List<string>();
        await Record.ExceptionAsync(() =>
            new Validated<int>(
                new AsFact<int>(_ => { asked.Add("first"); return true; }, "first"),
                new AsFact<int>(_ => { asked.Add("second"); return false; }, "second"),
                new AsFact<int>(_ => { asked.Add("third"); return true; }, "third")
            )
                .Act(1)
        );
        Assert.Equal(["first", "second"], asked);
    }

    [Fact]
    public async Task NamesTheBrokenFactsDescriptionInTheMessage() =>
        Assert.Contains(
            "title given",
            (await Assert.ThrowsAsync<UnfulfilledFactException>(() =>
                new Validated<string>(
                    new AsFact<string>(title => title.Length > 0, "title given")
                )
                    .Act("")
            )).Message
        );

    [Fact]
    public async Task NamesAFactOfItsOwnByTheNameItPasses() =>
        Assert.Contains(
            nameof(Positive),
            (await Assert.ThrowsAsync<UnfulfilledFactException>(() =>
                new Validated<int>(new Positive())
                    .Act(0)
            )).Message
        );

    [Fact]
    public async Task NamesTheBrokenFactsOwnClassWhereItHasNoDescription() =>
        Assert.Contains(
            nameof(AsFact<int>),
            (await Assert.ThrowsAsync<UnfulfilledFactException>(() =>
                new Validated<int>(
                    new AsFact<int>(number => number > 0)
                )
                    .Act(0)
            )).Message
        );

    [Fact]
    public void AsksNothingWhileTheChainIsBuilt()
    {
        var asked = 0;
        new AsSeed<int>(0)
            .Effect(
                new Validated<int>(_ => { asked++; return true; })
            );
        Assert.Equal(0, asked);
    }
}
