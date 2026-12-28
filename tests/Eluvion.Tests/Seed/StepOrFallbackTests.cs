using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class StepOrFallbackTests
{
    [Fact]
    public async Task FallsBackToAValue() =>
        Assert.Equal(
            0,
            await new AsSeed<int>(7)
                .CraftOrFallback(new AfterFailures(1), () => 0)
                .Yield()
        );

    [Fact]
    public async Task FallsBackToACraft() =>
        Assert.Equal(
            14,
            await new AsSeed<int>(7)
                .CraftOrFallback(new AfterFailures(1), new Doubled())
                .Yield()
        );

    [Fact]
    public async Task FallsBackToAValueInASection() =>
        Assert.Equal<OneOf<int, string>>(
            0,
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                .CraftOrFallback(new AfterFailures(1), () => 0)
                .Settled(new AsCraft<int, OneOf<int, string>>(number => number))
                .Yield()
        );

    [Fact]
    public async Task FallsBackToACraftInASection() =>
        Assert.Equal<OneOf<int, string>>(
            14,
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                .CraftOrFallback(new AfterFailures(1), new Doubled())
                .Settled(new AsCraft<int, OneOf<int, string>>(number => number))
                .Yield()
        );

    [Fact]
    public async Task RecordsTheFallbackInARecordedRun()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.CraftOrFallback(new AfterFailures(1), new Doubled())
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Contains(passages, passage => passage.Step == $"{typeof(Doubled)}");
    }
}
