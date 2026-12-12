using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests;

public sealed class BranchSmartsTests
{
    // ---- from a seed ----

    [Fact]
    public async Task Seed_BranchesIntoACraft() =>
        Assert.Equal(
            2,
            await new AsSeed<int>(1)
                .Branch(
                    () => true,
                    new AsCraft<int, int>(ipt => ipt + 1),
                    new AsCraft<int, int>(ipt => ipt - 1)
                )
                .Yield()
        );

    [Fact]
    public async Task Seed_BranchesIntoATrigger()
    {
        var fired = new List<string>();
        await new AsSeed<int>(1)
            .Branch(
                () => false,
                new AsTrigger(() => fired.Add("true")),
                new AsTrigger(() => fired.Add("false"))
            )
            .Yield();
        Assert.Equal(["false"], fired);
    }

    // ---- from a craft ----

    [Fact]
    public async Task Craft_BranchesIntoACraft() =>
        Assert.Equal(
            5,
            await new AsCraft<int, int>(ipt => ipt * 2)
                .Branch(
                    () => true,
                    new AsCraft<int, int>(crafted => crafted + 1),
                    new AsCraft<int, int>(crafted => crafted - 1)
                )
                .Yield(2)
        );

    [Fact]
    public async Task Craft_BranchesIntoATrigger()
    {
        var fired = new List<string>();
        await new AsCraft<int, int>(ipt => ipt)
            .Branch(
                () => true,
                new AsTrigger(() => fired.Add("true")),
                new AsTrigger(() => fired.Add("false"))
            )
            .Yield(1);
        Assert.Equal(["true"], fired);
    }

    // ---- from a flow ----

    [Fact]
    public async Task Flow_BranchesIntoACraft() =>
        Assert.Equal(
            [2, 3],
            await new AsSeed<IEnumerable<int>>(new List<int> { 1, 2 })
                .Spread()
                .Branch(
                    () => true,
                    new AsCraft<int, int>(spawned => spawned + 1),
                    new AsCraft<int, int>(spawned => spawned - 1)
                )
                .Drained()
                .Yield()
        );

    [Fact]
    public async Task Flow_BranchesIntoATrigger()
    {
        var fired = new List<string>();
        await new AsSeed<IEnumerable<int>>(new List<int> { 1, 2 })
            .Spread()
            .Branch(
                () => false,
                new AsTrigger(() => fired.Add("true")),
                new AsTrigger(() => fired.Add("false"))
            )
            .Drained()
            .Yield();
        Assert.Equal(["false", "false"], fired);
    }

    // ---- from an effect ----

    [Fact]
    public async Task Effect_BranchesIntoAnEffect()
    {
        var acted = new List<string>();
        await new InOrder<int>(acted, "origin")
            .Branch(
                () => true,
                new InOrder<int>(acted, "true"),
                new InOrder<int>(acted, "false")
            )
            .Act(1);
        Assert.Equal(["origin", "true"], acted);
    }

    [Fact]
    public async Task Effect_BranchesIntoACraft() =>
        Assert.Equal(
            2,
            await new AsEffect<int>(_ => { })
                .Branch(
                    () => true,
                    new AsCraft<int, int>(ipt => ipt + 1),
                    new AsCraft<int, int>(ipt => ipt - 1)
                )
                .Yield(1)
        );

    [Fact]
    public async Task Effect_BranchesIntoATrigger()
    {
        var fired = new List<string>();
        await new AsEffect<int>(_ => { })
            .Branch(
                () => false,
                new AsTrigger(() => fired.Add("true")),
                new AsTrigger(() => fired.Add("false"))
            )
            .Act(1);
        Assert.Equal(["false"], fired);
    }

    // ---- from a trigger ----

    [Fact]
    public async Task Trigger_BranchesIntoAnEffect()
    {
        var acted = new List<string>();
        await new AsTrigger(() => acted.Add("origin"))
            .Branch(
                () => false,
                new InOrder<int>(acted, "true"),
                new InOrder<int>(acted, "false")
            )
            .Act(1);
        Assert.Equal(["origin", "false"], acted);
    }

    [Fact]
    public async Task Trigger_BranchesIntoACraft() =>
        Assert.Equal(
            0,
            await new AsTrigger(() => { })
                .Branch(
                    () => false,
                    new AsCraft<int, int>(ipt => ipt + 1),
                    new AsCraft<int, int>(ipt => ipt - 1)
                )
                .Yield(1)
        );

    [Fact]
    public async Task Trigger_BranchesIntoATrigger()
    {
        var fired = new List<string>();
        await new AsTrigger(() => fired.Add("origin"))
            .Branch(
                () => true,
                new AsTrigger(() => fired.Add("true")),
                new AsTrigger(() => fired.Add("false"))
            )
            .Fire();
        Assert.Equal(["origin", "true"], fired);
    }
}
