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
    public async Task Act_DelegatesToWrappedTrigger()
    {
        var called = false;
        await new TriggerMorph(
            new AsTrigger(() => called = true)
        )
            .Fire();
        Assert.True(called);
    }

    [Fact]
    public async Task Trigger_ChainedTriggerExecutes()
    {
        var called = false;
        await new TriggerMorph(
            new AsTrigger(() => { })
        )
            .Trigger(
                new AsTrigger(() => called = true)
            )
            .Fire();
        Assert.True(called);
    }

    [Fact]
    public async Task Effect_TriggerExecutesViaEffect()
    {
        var called = false;
        await new TriggerMorph(
            new AsTrigger(() => called = true)
        )
            .Effect(
                new AsEffect<int>(_ => { })
            )
            .Act(0);
        Assert.True(called);
    }

    [Fact]
    public async Task InputPassesThroughUnchanged() =>
        Assert.Equal(
            42,
            await new TriggerMorph(
                new AsTrigger(() => { })
            )
                .Craft<int, int>(
                    new AsCraft<int, int>(x => x)
                )
                .Yield(42)
        );

    [Fact]
    public async Task StaysAStepOfTheRunWhereATriggerIsChainedOnIt()
    {
        var passages = new List<Passage>();
        var rung = new Rung(new List<string>(), "rung");
        await new Watched<int>(
            new AsSeed<int>(7)
                .Trigger(
                    rung
                        .Trigger(
                            new Rung(new List<string>(), "next")
                        )
                ),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Contains(passages, passage => passage.Step == rung);
    }

    [Fact]
    public async Task StaysAStepOfTheRunWhereAnEffectIsChainedOnIt()
    {
        var passages = new List<Passage>();
        var rung = new Rung(new List<string>(), "rung");
        await new Watched<int>(
            new AsSeed<int>(7)
                .Effect(
                    rung
                        .Effect(
                            new InList<int>(new List<int>())
                        )
                ),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Contains(passages, passage => passage.Step == rung);
    }

    [Fact]
    public async Task StaysAStepOfTheRunWhereACraftIsChainedOnIt()
    {
        var passages = new List<Passage>();
        var rung = new Rung(new List<string>(), "rung");
        await new Watched<int>(
            new AsSeed<int>(7)
                .Craft(
                    rung
                        .Craft(
                            new Doubled()
                        )
                ),
            new InList<Passage>(passages)
        )
            .Yield();
        Assert.Contains(passages, passage => passage.Step == rung);
    }
}
