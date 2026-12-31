using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Tests.Effect;

public sealed class AllAttemptedTests
{
    [Fact]
    public async Task ActsOnTheValuesAfterAFailedOne()
    {
        var acted = new List<int>();
        await Record.ExceptionAsync(() =>
            new AllAttempted<int>(
                new BrokenOn<int>(2, new SectionBroke("down"))
                    .Effect(new InList<int>(acted))
            ).Act([1, 2, 3])
        );
        Assert.Equal([1, 3], acted);
    }

    [Fact]
    public async Task ThrowsEachFailureInTheOrderOfTheValues() =>
        Assert.Equal(
            ["1 is down", "2 is down"],
            (
                await Assert.ThrowsAsync<AggregateException>(() =>
                    new AllAttempted<int>(new BrokenNumber())
                        .Act([1, 2])
                )
            ).InnerExceptions
                .Select(failure => failure.Message)
        );

    [Fact]
    public async Task ReportsATimeoutLikeAnyFailure() =>
        Assert.IsType<TaskCanceledException>(
            (
                await Assert.ThrowsAsync<AggregateException>(() =>
                    new AllAttempted<int>(
                        new Broken<int>(new TaskCanceledException())
                    ).Act([1])
                )
            ).InnerException
        );

    [Fact]
    public async Task LetsTheValuesPassIfNoneFails() =>
        Assert.Equal(
            [1, 2],
            await new AsSeed<IEnumerable<int>>([1, 2])
                .AllAttempted(new InList<int>(new List<int>()))
                .Yield()
        );

    [Fact]
    public async Task ActsOnEveryValueOfASection()
    {
        var acted = new List<int>();
        await new AsSeed<IEnumerable<int>>([1, 2])
            .VerifiedAgainst(new ConditionalCraft<IEnumerable<int>, string>(numbers => numbers.Any() is false, _ => "empty"))
            .AllAttempted(new InList<int>(acted))
            .Settled(new AsCraft<IEnumerable<int>, string>(_ => "listed"))
            .Yield();
        Assert.Equal([1, 2], acted);
    }

    [Fact]
    public async Task ActsOnNoValueAfterACancellation()
    {
        using var source = new CancellationTokenSource();
        var acted = new List<int>();
        await Record.ExceptionAsync(() =>
            new AllAttempted<int>(
                new TokenIgnoringEffect<int>(new InList<int>(acted))
                    .Effect(new CancelledRun<int>(source))
            ).Act([1, 2], source.Token)
        );
        Assert.Equal([1], acted);
    }

    [Fact]
    public async Task ThrowsACancellationWithoutAFailure()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new AllAttempted<int>(new CancelledRun<int>(source))
                .Act([1, 2], source.Token)
        );
    }

    [Fact]
    public async Task KeepsTheEarlierFailuresOfACancelledRunAsItsCause()
    {
        using var source = new CancellationTokenSource();
        Assert.Equal(
            ["down"],
            Assert.IsType<AggregateException>(
                (
                    await Assert.ThrowsAsync<OperationCanceledException>(() =>
                        new AsUseCase<IEnumerable<int>, IEnumerable<int>>(seed =>
                            seed.AllAttempted(
                                new BrokenOn<int>(1, new SectionBroke("down"))
                                    .Effect(new CancelledRun<int>(source))
                                    .Effect(
                                        new Broken<int>(new OperationCanceledException(source.Token))
                                    )
                            )
                        ).Yield([1, 2, 3], source.Token)
                    )
                ).InnerException
            ).InnerExceptions
                .Select(failure => failure.Message)
        );
    }

    [Fact]
    public async Task GivesEachValueTheToken()
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await new AllAttempted<int>(new NotedToken<int>(tokens))
            .Act([1, 2], source.Token);
        Assert.Equal([source.Token, source.Token], tokens);
    }

    [Fact]
    public async Task RecordsTheEffectOnEachValueInARecordedRun()
    {
        var passages = new List<Passage>();
        await Record.ExceptionAsync(() =>
            new AsUseCase<IEnumerable<int>, IEnumerable<int>>(seed =>
                seed.AllAttempted(
                    new BrokenOn<int>(1, new SectionBroke("down"))
                )
            ).Extended(
                new RecordedSteps(new ListRecording(passages))
            ).Yield([1, 2])
        );
        Assert.Equal(
            [Deed.Threw, Deed.Acted],
            passages
                .Where(passage => passage.Step == $"{typeof(BrokenOn<int>)}")
                .Select(passage => passage.Deed)
        );
    }

    [Fact]
    public async Task RecordsTheEffectOnEachValueOfASection()
    {
        var passages = new List<Passage>();
        await new AsUseCase<IEnumerable<int>, string>(seed =>
            seed
                .VerifiedAgainst(new ConditionalCraft<IEnumerable<int>, string>(numbers => numbers.Any() is false, _ => "empty"))
                .AllAttempted(new InList<int>(new List<int>()))
                .Settled(new AsCraft<IEnumerable<int>, string>(_ => "listed"))
        ).Extended(
            new RecordedSteps(new ListRecording(passages))
        ).Yield([1, 2]);
        Assert.Equal(
            2,
            passages
                .Count(passage => passage.Step == $"{typeof(InList<int>)}" && passage.Deed == Deed.Acted)
        );
    }

    [Fact]
    public async Task ThrowsTheFailureOfTheSequenceAfterThoseOfItsValues() =>
        Assert.Equal(
            ["1 is down", "2 is down", "no more"],
            (
                await Assert.ThrowsAsync<AggregateException>(() =>
                    new AllAttempted<int>(new BrokenNumber())
                        .Act(
                            new[] { 1, 2 }
                                .Concat(
                                    new BrokenSequence<int>(new SectionBroke("no more"))
                                )
                        )
                )
            ).InnerExceptions
                .Select(failure => failure.Message)
        );
}
