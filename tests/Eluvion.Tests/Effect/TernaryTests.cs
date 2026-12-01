using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Fact;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class TernaryTests
{
    [Fact]
    public async Task ActsThroughTheReactionForATrueFact()
    {
        var acted = new List<string>();
        await new Ternary<int>(
            new Rechecked(() => true),
            new InOrder<int>(acted, "true"),
            new InOrder<int>(acted, "false")
        ).Act(1);
        Assert.Equal(["true"], acted);
    }

    [Fact]
    public async Task ActsThroughTheOtherReactionForAFalseFact()
    {
        var acted = new List<string>();
        await new Ternary<int>(
            new Rechecked(() => false),
            new InOrder<int>(acted, "true"),
            new InOrder<int>(acted, "false")
        ).Act(1);
        Assert.Equal(["false"], acted);
    }

    [Fact]
    public async Task FiresTheTriggerTheFactPicks()
    {
        var fired = new List<string>();
        await new Ternary<int>(
            new Rechecked(() => false),
            new AsTrigger(() => fired.Add("true")),
            new AsTrigger(() => fired.Add("false"))
        ).Act(1);
        Assert.Equal(["false"], fired);
    }

    [Fact]
    public async Task FiresTheTriggerTheConditionPicks()
    {
        var fired = new List<string>();
        await new Ternary<int>(
            () => true,
            new AsTrigger(() => fired.Add("true")),
            new AsTrigger(() => fired.Add("false"))
        ).Act(1);
        Assert.Equal(["true"], fired);
    }

    [Fact]
    public async Task PicksATriggerWrappedAsAnEffect()
    {
        var acted = new List<string>();
        await new Ternary<int>(
            () => false,
            new InOrder<int>(acted, "true"),
            new AsEffect<int>(new AsTrigger(() => acted.Add("false")))
        ).Act(1);
        Assert.Equal(["false"], acted);
    }

    [Fact]
    public async Task LetsTheValueTravelOnUnchanged()
        => Assert.Equal(42, await new AsSeed<int>(42)
            .Ternary(() => true, new AsEffect<int>(_ => { }), new AsEffect<int>(_ => { }))
            .Yield());

    [Fact]
    public async Task AsksTheConditionOncePerYield()
    {
        var asked = 0;
        await new AsSeed<int>(1)
            .Ternary(
                () => { asked++; return true; },
                new AsEffect<int>(_ => { }),
                new AsEffect<int>(_ => { })
            )
            .Yield();
        Assert.Equal(1, asked);
    }

    [Fact]
    public async Task FollowsAChangingCondition()
    {
        var acted = new List<string>();
        var deletable = true;
        var chain = new AsSeed<int>(1).Ternary(
            () => deletable,
            new InOrder<int>(acted, "true"),
            new InOrder<int>(acted, "false")
        );
        await chain.Yield();
        deletable = false;
        await chain.Yield();
        Assert.Equal(["true", "false"], acted);
    }

    [Fact]
    public void AsksNothingWhileTheChainIsBuilt()
    {
        var asked = 0;
        new AsSeed<int>(1).Ternary(
            () => { asked++; return true; },
            new AsEffect<int>(_ => { }),
            new AsEffect<int>(_ => { })
        );
        Assert.Equal(0, asked);
    }

    [Fact]
    public async Task PicksAReactionForACraftedValue()
    {
        var acted = new List<string>();
        await new AsCraft<int, int>(ipt => ipt + 1)
            .Ternary(
                new Rechecked(() => true),
                new InOrder<int>(acted, crafted => $"true:{crafted}"),
                new InOrder<int>(acted, "false")
            )
            .Yield(1);
        Assert.Equal(["true:2"], acted);
    }

    [Fact]
    public async Task PicksAReactionPerSpawnedValue()
    {
        var acted = new List<string>();
        await new AsSeed<IEnumerable<int>>(new List<int> { 1, 2 })
            .Spread()
            .Ternary(
                () => true,
                new InOrder<int>(acted, spawned => $"true:{spawned}"),
                new InOrder<int>(acted, "false")
            )
            .Drained()
            .Yield();
        Assert.Equal(["true:1", "true:2"], acted);
    }
}
