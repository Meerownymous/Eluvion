using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Tests.UseCase;

public sealed class RetryingWhenTests
{
    [Fact]
    public async Task RunsOnceIfTheOutcomeIsCurrent()
    {
        var noted = new List<int>();
        await new NumberCounting(noted)
            .RetryingWhen(_ => false, attempts: 3)
            .Yield(7);
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task GivesTheFirstCurrentOutcome() =>
        Assert.Equal(
            2,
            await new NumberCounting(new List<int>())
                .RetryingWhen(count => count < 2, attempts: 5)
                .Yield(7)
        );

    [Fact]
    public async Task RunsAsOftenAsItsAttempts()
    {
        var noted = new List<int>();
        await new NumberCounting(noted)
            .RetryingWhen(_ => true, attempts: 3)
            .Yield(7);
        Assert.Equal([7, 7, 7], noted);
    }

    [Fact]
    public async Task GivesTheOutcomeOfTheLastAttemptEvenIfItIsOutdated() =>
        Assert.Equal(
            3,
            await new NumberCounting(new List<int>())
                .RetryingWhen(_ => true, attempts: 3)
                .Yield(7)
        );

    [Fact]
    public async Task BuildsTheChainAgainForEachAttempt()
    {
        var built = 0;
        await new AsUseCase<int, int>(seed =>
        {
            built++;
            return seed;
        }).RetryingWhen(_ => true, attempts: 3)
            .Yield(7);
        Assert.Equal(3, built);
    }

    [Fact]
    public async Task ReadsTheWishOnlyOnce()
    {
        var read = 0;
        await new NumberCounting(new List<int>())
            .RetryingWhen(_ => true, attempts: 3)
            .Outcome(new AsSeed<int>(() => read++));
        Assert.Equal(1, read);
    }

    [Fact]
    public async Task RunsOnceIfTheUseCaseThrows()
    {
        var noted = new List<int>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, int>(seed =>
                seed
                    .Effect(new InList<int>(noted))
                    .Effect(
                        new Broken<int>(new SectionBroke("down"))
                    )
            ).RetryingWhen(_ => true, attempts: 3)
                .Yield(7)
        );
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task RunsNoMoreAfterACancellation()
    {
        using var source = new CancellationTokenSource();
        var noted = new List<int>();
        await Record.ExceptionAsync(() =>
            new NumberCounting(noted)
                .RetryingWhen(
                    _ =>
                    {
                        source.Cancel();
                        return true;
                    },
                    attempts: 3
                ).Yield(7, source.Token)
        );
        Assert.Equal([7], noted);
    }

    [Fact]
    public async Task BuildsNoFurtherChainAfterACancellation()
    {
        using var source = new CancellationTokenSource();
        var built = 0;
        await Record.ExceptionAsync(() =>
            new AsUseCase<int, int>(seed =>
            {
                built++;
                return seed;
            }).RetryingWhen(
                _ =>
                {
                    source.Cancel();
                    return true;
                },
                attempts: 3
            ).Yield(7, source.Token)
        );
        Assert.Equal(1, built);
    }

    [Fact]
    public async Task RecordsTheStepsAfterTheLastAttempt()
    {
        var passages = new List<Passage>();
        await new AsUseCase<int, int>(seed =>
            seed
                .Opened(
                    new RetryingWhenOpening<int, int>(
                        new NumberDoubling(),
                        _ => false,
                        attempts: 1
                    )
                ).Effect(new InList<int>(new List<int>()))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield(3);
        Assert.Contains(
            $"{typeof(InList<int>)}",
            passages.Select(passage => passage.Step)
        );
    }

    [Fact]
    public async Task RecordsTheStepsOfEachAttempt()
    {
        var passages = new List<Passage>();
        await new NumberDoubling()
            .RetryingWhen(_ => true, attempts: 2)
            .Extended(
                new RecordedSteps(new ListRecording(passages))
            ).Yield(3);
        Assert.Equal(
            [Deed.Took, Deed.Yielded, Deed.Took, Deed.Yielded],
            passages
                .Where(passage => passage.Step == $"{typeof(Doubled)}")
                .Select(passage => passage.Deed)
        );
    }
}
