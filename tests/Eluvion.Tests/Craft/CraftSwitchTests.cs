using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class CraftSwitchTests
{
    [Fact]
    public async Task YieldsThroughTheFirstCaseThatAnswers() =>
        Assert.Equal(
            "small",
            await new CraftSwitch<int, string>(
                [
                    new AsCase<int, string>(number => number < 10, _ => "small"),
                    new AsCase<int, string>(number => number < 100, _ => "medium")
                ],
                new AsCraft<int, string>(_ => "large")
            )
                .Yield(5)
        );

    [Fact]
    public async Task AsksTheCasesInTheirOrder() =>
        Assert.Equal(
            "medium",
            await new CraftSwitch<int, string>(
                [
                    new AsCase<int, string>(number => number < 10, _ => "small"),
                    new AsCase<int, string>(number => number < 100, _ => "medium")
                ],
                new AsCraft<int, string>(_ => "large")
            )
                .Yield(50)
        );

    [Fact]
    public async Task YieldsOtherwiseWhereNoCaseAnswers() =>
        Assert.Equal(
            "large",
            await new CraftSwitch<int, string>(
                [
                    new AsCase<int, string>(number => number < 10, _ => "small")
                ],
                new AsCraft<int, string>(_ => "large")
            )
                .Yield(500)
        );

    [Fact]
    public async Task AsksNoCaseAfterTheOneThatAnswers()
    {
        var asked = new List<string>();
        await new CraftSwitch<int, int>(
            [
                new AsCase<int, int>(_ => { asked.Add("first"); return true; }, number => number),
                new AsCase<int, int>(_ => { asked.Add("second"); return true; }, number => number)
            ],
            new AsCraft<int, int>(number => number)
        )
            .Yield(1);
        Assert.Equal(["first"], asked);
    }

    [Fact]
    public async Task TakesCasesOfTheirOwn() =>
        Assert.Equal(
            "negative",
            await new AsSeed<int>(-3)
                .Switch(
                    [new Negative()],
                    otherwise: new AsCraft<int, string>(_ => "positive")
                )
                .Yield()
        );

    [Fact]
    public async Task SwitchesTheOutputOfACraft() =>
        Assert.Equal(
            "negative",
            await new AsCraft<int, int>(number => -number)
                .Switch(
                    [new Negative()],
                    otherwise: new AsCraft<int, string>(_ => "positive")
                )
                .Yield(3)
        );

    [Fact]
    public void AsksNothingWhileTheChainIsBuilt()
    {
        var asked = 0;
        new AsSeed<int>(1)
            .Switch(
                [
                    new AsCase<int, int>(_ => { asked++; return true; }, number => number)
                ],
                otherwise: new AsCraft<int, int>(number => number)
            );
        Assert.Equal(0, asked);
    }
}
