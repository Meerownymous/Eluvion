using Eluvion.Watch;
using Eluvion.Tests.Examples;
using Eluvion.Seed;
using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Trigger;

public sealed class TriggerEnvelopeTests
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

    [Fact]
    public async Task Effect_TriggerExecutesViaEffect()
    {
        var called = false;
        await new TriggerMorph(
            new AsTrigger(() => called = true)
        ).Effect(
            new AsEffect<int>(_ => { })
        ).Act(0);
        Assert.True(called);
    }

    [Fact]
    public async Task InputPassesThroughUnchanged() =>
        Assert.Equal(
            42,
            await new TriggerMorph(
                new AsTrigger(() => { })
            ).Craft<int, int>(
                new AsCraft<int, int>(x => x)
            ).Yield(42)
        );

    [Fact]
    public async Task StaysAStepOfTheRunWhereATriggerIsChainedOnIt()
    {
        var passages = new List<Passage>();
        var written = new WrittenLine(new List<string>(), "written");
        await new Watched<int>(
            new AsSeed<int>(7)
                .Trigger(
                    written
                        .Trigger(
                            new WrittenLine(new List<string>(), "next")
                        )
                ),
            new InList<Passage>(passages)
        ).Yield();
        Assert.Contains(passages, passage => passage.Step == written);
    }

    [Fact]
    public async Task StaysAStepOfTheRunWhereAnEffectIsChainedOnIt()
    {
        var passages = new List<Passage>();
        var written = new WrittenLine(new List<string>(), "written");
        await new Watched<int>(
            new AsSeed<int>(7)
                .Effect(
                    written
                        .Effect(
                            new InList<int>(new List<int>())
                        )
                ),
            new InList<Passage>(passages)
        ).Yield();
        Assert.Contains(passages, passage => passage.Step == written);
    }

    [Fact]
    public async Task StaysAStepOfTheRunWhereACraftIsChainedOnIt()
    {
        var passages = new List<Passage>();
        var written = new WrittenLine(new List<string>(), "written");
        await new Watched<int>(
            new AsSeed<int>(7)
                .Craft(
                    written
                        .Craft(
                            new Doubled()
                        )
                ),
            new InList<Passage>(passages)
        ).Yield();
        Assert.Contains(passages, passage => passage.Step == written);
    }
}
