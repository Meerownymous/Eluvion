using Eluvion.Craft;
using Eluvion.Seed;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class CraftBranchTests
{
    [Fact]
    public async Task YieldsThroughTheCraftTheConditionPicks() =>
        Assert.Equal(
            2,
            await new CraftBranch<int, int>(
                () => true,
                new AsCraft<int, int>(ipt => ipt + 1),
                new AsCraft<int, int>(ipt => ipt - 1)
            )
                .Yield(1)
        );

    [Fact]
    public async Task YieldsThroughTheOtherCraftWhereItDoesNot() =>
        Assert.Equal(
            0,
            await new CraftBranch<int, int>(
                () => false,
                new AsCraft<int, int>(ipt => ipt + 1),
                new AsCraft<int, int>(ipt => ipt - 1)
            )
                .Yield(1)
        );

    [Fact]
    public async Task AsksTheConditionAtEveryYield()
    {
        var takeFirst = true;
        var craft = new CraftBranch<int, int>(
            () => takeFirst,
            new AsCraft<int, int>(_ => 1),
            new AsCraft<int, int>(_ => 2)
        );
        var before = await craft.Yield(0);
        takeFirst = false;
        Assert.Equal(
            (1, 2),
            (before, await craft.Yield(0))
        );
    }

    [Fact]
    public void AsksNothingWhileTheChainIsBuilt()
    {
        var asked = 0;
        new AsSeed<int>(1)
            .Craft(
                new CraftBranch<int, int>(
                    () => { asked++; return true; },
                    new AsCraft<int, int>(_ => 1),
                    new AsCraft<int, int>(_ => 2)
                )
            );
        Assert.Equal(0, asked);
    }
}
