using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Seed;

public sealed class RetryingWhenTests
{
    [Fact]
    public async Task RunsOnceIfTheOutcomeIsCurrent()
    {
        var noted = new List<int>();
        await 7.AsSeed()
            .RetryingWhen(
                _ => false,
                attempts: 3,
                seed => seed.Effect(new InList<int>(noted))
            ).Yield();
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task GivesTheFirstCurrentOutcome()
    {
        var noted = new List<int>();
        Assert.Equal(
            2,
            await 7.AsSeed()
                .RetryingWhen(
                    count => count < 2,
                    attempts: 5,
                    seed =>
                        seed
                            .Effect(new InList<int>(noted))
                            .Craft(_ => noted.Count)
                ).Yield()
        );
    }

    [Fact]
    public async Task RunsAsOftenAsItsAttempts()
    {
        var noted = new List<int>();
        await 7.AsSeed()
            .RetryingWhen(
                _ => true,
                attempts: 3,
                seed => seed.Effect(new InList<int>(noted))
            ).Yield();
        Assert.Equal([7, 7, 7], noted);
    }

    [Fact]
    public async Task GivesTheOutcomeOfTheLastAttemptEvenIfItIsOutdated()
    {
        var noted = new List<int>();
        Assert.Equal(
            3,
            await 7.AsSeed()
                .RetryingWhen(
                    _ => true,
                    attempts: 3,
                    seed =>
                        seed
                            .Effect(new InList<int>(noted))
                            .Craft(_ => noted.Count)
                ).Yield()
        );
    }

    [Fact]
    public async Task BuildsTheChainAgainForEachAttempt()
    {
        var built = 0;
        await 7.AsSeed()
            .RetryingWhen(
                _ => true,
                attempts: 3,
                seed =>
                {
                    built++;
                    return seed;
                }
            ).Yield();
        Assert.Equal(3, built);
    }

    [Fact]
    public async Task GivesTheOutcomeOfASection() =>
        Assert.Equal(
            "negative",
            (
                await (-7).AsSeed()
                    .RetryingWhen(
                        _ => true,
                        attempts: 2,
                        seed =>
                            seed
                                .VerifiedAgainst(new ConditionalCraft<int, OneOf<int, string>>(number => number < 0, _ => "negative"))
                                .Craft(new AsCraft<int, OneOf<int, string>>(number => number))
                    ).Yield()
            ).Value
        );

    [Fact]
    public async Task RunsTheStepsBeforeItOnce()
    {
        var noted = new List<int>();
        await 7.AsSeed()
            .Effect(new InList<int>(noted))
            .RetryingWhen(_ => true, attempts: 3, seed => seed)
            .Yield();
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task RunsOnceIfAStepThrows()
    {
        var noted = new List<int>();
        await Record.ExceptionAsync(() =>
            7.AsSeed()
                .RetryingWhen(
                    _ => true,
                    attempts: 3,
                    seed =>
                        seed
                            .Effect(new InList<int>(noted))
                            .Effect(new Broken<int>(new SectionBroke("down")))
                ).Yield()
        );
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task ThrowsWhatAStepThrows()
    {
        var broken = new Broken<int>(new SectionBroke("down"));
        await Assert.ThrowsAsync<SectionBroke>(() =>
            7.AsSeed()
                .RetryingWhen(_ => true, attempts: 3, seed => seed.Effect(broken))
                .Yield()
        );
    }

    [Fact]
    public async Task BuildsNoFurtherChainAfterACancellation()
    {
        using var source = new CancellationTokenSource();
        var built = 0;
        await Record.ExceptionAsync(() =>
            7.AsSeed()
                .RetryingWhen(
                    _ =>
                    {
                        source.Cancel();
                        return true;
                    },
                    attempts: 3,
                    seed =>
                    {
                        built++;
                        return seed;
                    }
                ).Yield(source.Token)
        );
        Assert.Equal(1, built);
    }

    [Fact]
    public async Task ThrowsACancellationBetweenTwoAttempts()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            7.AsSeed()
                .RetryingWhen(
                    _ =>
                    {
                        source.Cancel();
                        return true;
                    },
                    attempts: 3,
                    seed => seed
                ).Yield(source.Token)
        );
    }

    [Fact]
    public async Task RecordsTheStepsAfterTheLastAttempt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(wish =>
            wish
                .RetryingWhen(_ => false, attempts: 1, seed => seed)
                .Effect(new InList<int>(new List<int>()))
        ).Extended(new RecordedSteps(new ListRecording(passages)))
            .Yield(3);
        Assert.Contains(
            $"{typeof(InList<int>)}",
            passages.Select(passage => passage.Step)
        );
    }

    [Fact]
    public async Task RecordsTheStepsOfEachAttempt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(wish =>
            wish.RetryingWhen(
                _ => true,
                attempts: 2,
                seed => seed.Craft(new Doubled())
            )
        ).Extended(new RecordedSteps(new ListRecording(passages)))
            .Yield(3);
        Assert.Equal(
            [Deed.Took, Deed.Yielded, Deed.Took, Deed.Yielded],
            passages
                .Where(passage => passage.Step == $"{typeof(Doubled)}")
                .Select(passage => passage.Deed)
        );
    }
}
