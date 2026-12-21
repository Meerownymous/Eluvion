using Eluvion.Tests.Examples;
using Eluvion.Seed;
using Eluvion.Craft;
using Eluvion.Extend;
using Eluvion.Effect;
using Eluvion.Trigger;
using Eluvion.UseCase;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class CraftEnvelopeTests
{
    [Fact]
    public async Task Act_DelegatesToWrappedCraft() =>
        Assert.Equal(
            42,
            await new CraftMorph<int, int>(
                new AsCraft<int, int>(x => x * 2)
            ).Yield(21)
        );

    [Fact]
    public async Task Trigger_DelegatesToOrigin()
    {
        var called = false;
        await new CraftMorph<int, int>(
            new AsCraft<int, int>(x => x)
        ).Trigger(
            new AsTrigger(() => called = true)
        ).Yield(0);
        Assert.True(called);
    }

    [Fact]
    public async Task Effect_DelegatesToOrigin()
    {
        var received = 0;
        await new CraftMorph<int, int>(
            new AsCraft<int, int>(x => x * 2)
        ).Effect(
            new AsEffect<int>(value => received = value)
        ).Yield(21);
        Assert.Equal(42, received);
    }

    [Fact]
    public async Task DelegatesToOrigin() =>
        Assert.Equal(
            "42",
            await new CraftMorph<int, int>(
                new AsCraft<int, int>(x => x * 2)
            ).Craft(
                new AsCraft<int, string>(x => x.ToString())
            ).Yield(21)
        );

    [Fact]
    public async Task RecordsAsTheOneStepOfItsLinkWhereACraftIsChainedOnIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Craft(
                new Doubled()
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
            [typeof(CraftLink<int, int, int>)],
            passages.Select(passage => passage.Step)
                .Distinct()
        );
    }

    [Fact]
    public async Task RecordsAsTheOneStepOfItsLinkWhereAnEffectIsChainedOnIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Craft(
                new Doubled()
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
            [typeof(CraftLink<int, int, int>)],
            passages.Select(passage => passage.Step)
                .Distinct()
        );
    }

    [Fact]
    public async Task RecordsAsTheOneStepOfItsLinkWhereATriggerIsChainedOnIt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.Craft(
                new Doubled()
                    .Trigger(
                        new WrittenLine(new List<string>(), "written")
                    )
            )
        ).Extended(
            new RecordedSteps(
                new ListRecording(passages)
            )
        ).Yield(21);
        Assert.Equal(
            [typeof(CraftLink<int, int, int>)],
            passages.Select(passage => passage.Step)
                .Distinct()
        );
    }
}
