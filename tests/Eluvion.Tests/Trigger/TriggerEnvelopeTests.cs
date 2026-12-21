using Eluvion.Tests.Examples;
using Eluvion.Seed;
using Eluvion.Craft;
using Eluvion.Extend;
using Eluvion.Effect;
using Eluvion.Trigger;
using Eluvion.UseCase;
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
    public async Task RecordsAsTheOneStepOfItsLinkWhereATriggerIsChainedOnIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Trigger(
                new WrittenLine(new List<string>(), "first")
                    .Trigger(
                        new WrittenLine(new List<string>(), "second")
                    )
            )
        ).Extended(
            new RecordedSteps(
                new ListRecording(passages)
            )
        ).Yield(21);
        Assert.Equal(
            [typeof(TriggerLink)],
            passages.Select(passage => passage.Step)
                .Distinct()
        );
    }

    [Fact]
    public async Task RecordsAsTheOneStepOfItsLinkWhereAnEffectIsChainedOnIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Effect(
                new WrittenLine(new List<string>(), "written")
                    .Effect(
                        new InList<int>(new List<int>())
                    )
            )
        ).Extended(
            new RecordedSteps(
                new ListRecording(passages)
            )
        ).Yield(21);
        Assert.Equal(
            [typeof(EffectLink<int>)],
            passages.Select(passage => passage.Step)
                .Distinct()
        );
    }

    [Fact]
    public async Task RecordsAsTheOneStepOfItsLinkWhereACraftIsChainedOnIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Craft(
                new WrittenLine(new List<string>(), "written")
                    .Craft(
                        new Doubled()
                    )
            )
        ).Extended(
            new RecordedSteps(
                new ListRecording(passages)
            )
        ).Yield(21);
        Assert.Equal(
            [typeof(Triggered<int, int>)],
            passages.Select(passage => passage.Step)
                .Distinct()
        );
    }
}
