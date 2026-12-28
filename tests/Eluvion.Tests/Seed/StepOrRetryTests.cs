using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class StepOrRetryTests
{
    [Fact]
    public async Task TriesACraftAgain() =>
        Assert.Equal(
            7,
            await new AsSeed<int>(7)
                .CraftOrRetry(new AfterFailures(2), attempts: 3)
                .Yield()
        );

    [Fact]
    public async Task TriesACraftOfASectionAgain() =>
        Assert.Equal<OneOf<int, string>>(
            7,
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                .CraftOrRetry(new AfterFailures(2), attempts: 3)
                .Settled(new AsCraft<int, OneOf<int, string>>(number => number))
                .Yield()
        );

    [Fact]
    public async Task TriesAnEffectAgain() =>
        Assert.Equal(
            7,
            await new AsSeed<int>(7)
                .EffectOrRetry(
                    new CraftAsEffect<int, int>(new AfterFailures(2)),
                    attempts: 3
                ).Yield()
        );

    [Fact]
    public async Task TriesAnEffectOfASectionAgain() =>
        Assert.Equal<OneOf<int, string>>(
            7,
            await new AsSeed<int>(7)
                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                .EffectOrRetry(
                    new CraftAsEffect<int, int>(new AfterFailures(2)),
                    attempts: 3
                ).Settled(new AsCraft<int, OneOf<int, string>>(number => number))
                .Yield()
        );

    [Fact]
    public async Task RecordsEachAttemptInARecordedRun()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed.CraftOrRetry(new AfterFailures(2), attempts: 3)
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Equal(
            [Deed.Took, Deed.Threw, Deed.Took, Deed.Threw, Deed.Took, Deed.Yielded],
            passages
                .Where(passage => passage.Step == $"{typeof(AfterFailures)}")
                .Select(passage => passage.Deed)
        );
    }
}
