using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Trigger;

public sealed class TriggerMorphTests
{
    [Fact]
    public async Task Fire_DelegatesToTheInnerTrigger()
    {
        var called = false;
        await new TriggerMorph(
            new AsTrigger(() => called = true)
        ).Fire();
        Assert.True(called);
    }

    [Fact]
    public async Task ImplicitFromAction_RunsOnFire()
    {
        var called = false;
        TriggerMorph triggerMorph = (Action)(() => called = true);
        await triggerMorph.Fire();
        Assert.True(called);
    }

    [Fact]
    public async Task Trigger_ChainedTriggerExecutes()
    {
        var called = false;
        await new TriggerMorph(
            new AsTrigger(() => { })
        ).Trigger(
            new AsTrigger(() => called = true)
        ).Fire();
        Assert.True(called);
    }
}
