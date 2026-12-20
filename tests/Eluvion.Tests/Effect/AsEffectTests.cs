using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class AsEffectTests
{
    [Fact]
    public async Task Act_WithAsyncFunc_ReceivesCorrectInput()
    {
        var received = 0;
        await new AsEffect<int>(value => received = value)
            .Act(42);
        Assert.Equal(42, received);
    }

    [Fact]
    public async Task Act_WithSyncAction_ReceivesCorrectInput()
    {
        var received = 0;
        await new AsEffect<int>(value => received = value)
            .Act(42);
        Assert.Equal(42, received);
    }

    [Fact]
    public async Task Act_WithParamlessFuncTask_Executes()
    {
        var called = false;
        await new AsEffect<int>(() => { called = true; return Task.CompletedTask; })
            .Act(0);
        Assert.True(called);
    }

    [Fact]
    public async Task Act_WithTrigger_FiresTheTrigger()
    {
        var called = false;
        await new AsEffect<int>(
            new AsTrigger(() => called = true)
        ).Act(0);
        Assert.True(called);
    }

    [Fact]
    public async Task Effect_BothEffectsReceiveSameInput()
    {
        var sum = 0;
        await new AsEffect<int>(value => sum += value)
            .Effect(
                new AsEffect<int>(value => sum += value)
            ).Act(21);
        Assert.Equal(42, sum);
    }

    [Fact]
    public async Task Trigger_ChainedTriggerExecutes()
    {
        var called = false;
        await new AsEffect<int>(_ => { })
            .Trigger(
                new AsTrigger(() => called = true)
            ).Act(0);
        Assert.True(called);
    }

    [Fact]
    public async Task InputFlowsThroughCraft() =>
        Assert.Equal(
            42,
            await new AsEffect<int>(_ => { })
                .Craft(
                    new AsCraft<int, int>(x => x)
                ).Yield(42)
        );

    [Fact]
    public async Task Craft_LetsTheEffectActOnTheInput()
    {
        var seen = 0;
        Assert.Equal(
            (43, 42),
            (
                await new AsEffect<int>(value => seen = value)
                    .Craft(
                        new AsCraft<int, int>(x => x + 1)
                    ).Yield(42),
                seen
            )
        );
    }
}
