using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Flow;
using Eluvion.Reversible;
using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Eluvion.Watch;
using OneOf;
using Xunit;

namespace Eluvion.Tests;

public sealed class CancellationTests
{
    [Theory]
    [ClassData(typeof(ChainsAroundCraft))]
    public async Task GivesEachStepTheToken(string _, Func<ISeed<int>, ICraft<int, int>, ISeed<int>> chain)
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await new AsUseCase<int, int>(seed =>
            chain(
                seed,
                new Unchanged<int>(new NotedToken<int>(tokens))
            )
        ).Yield(1, source.Token);
        Assert.Equal([source.Token], tokens);
    }

    [Theory]
    [ClassData(typeof(ChainsAroundCraft))]
    public async Task GivesEachRecordedStepTheToken(string _, Func<ISeed<int>, ICraft<int, int>, ISeed<int>> chain)
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await new AsUseCase<int, int>(seed =>
            chain(
                seed,
                new Unchanged<int>(new NotedToken<int>(tokens))
            )
        ).Extended(new RecordedSteps(new NoRecording()))
            .Yield(1, source.Token);
        Assert.Equal([source.Token], tokens);
    }

    [Theory]
    [ClassData(typeof(ChainsAroundCraft))]
    public async Task ThrowsWhereAStepIsCancelled(string _, Func<ISeed<int>, ICraft<int, int>, ISeed<int>> chain)
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new AsUseCase<int, int>(seed =>
                chain(
                    seed,
                    new Unchanged<int>(new CancelledRun<int>(source))
                )
            ).Yield(1, source.Token)
        );
    }

    [Theory]
    [ClassData(typeof(ChainsAfterEffect))]
    public async Task StartsNoStepAfterTheCancellation(
        string _, Func<IEffect<int>, IList<int>, ISeed<int>> chain
    )
    {
        using var source = new CancellationTokenSource();
        var ran = new List<int>();
        await Record.ExceptionAsync(() =>
            chain(new CancelledRun<int>(source), ran)
                .Yield(source.Token)
        );
        Assert.Empty(ran);
    }

    [Theory]
    [ClassData(typeof(ChainsAfterEffect))]
    public async Task StartsTheNextStepOfARunThatIsNotCancelled(
        string _, Func<IEffect<int>, IList<int>, ISeed<int>> chain
    )
    {
        var ran = new List<int>();
        await chain(new Kept<int>(), ran)
            .Yield();
        Assert.Equal([1], ran);
    }

    [Fact]
    public async Task ReportsAFailureOfACancelledRunAsItsCause()
    {
        using var source = new CancellationTokenSource();
        Assert.IsType<SectionBroke>(
            (
                await Assert.ThrowsAsync<OperationCanceledException>(() =>
                    new AsUseCase<int, int>(seed =>
                        seed.Effect(new BrokenAfter<int>(new CancelledRun<int>(source)))
                    ).Yield(1, source.Token)
                )
            ).InnerException
        );
    }

    [Theory]
    [ClassData(typeof(ChainsAroundCraft))]
    public async Task ReportsTheFailureOfEachStepInACancelledRun(string _, Func<ISeed<int>, ICraft<int, int>, ISeed<int>> chain)
    {
        using var source = new CancellationTokenSource();
        Assert.IsType<SectionBroke>(
            (
                await Assert.ThrowsAsync<OperationCanceledException>(() =>
                    new AsUseCase<int, int>(seed =>
                        chain(
                            seed,
                            new Unchanged<int>(new BrokenAfter<int>(new CancelledRun<int>(source)))
                        )
                    ).Yield(1, source.Token)
                )
            ).InnerException
        );
    }

    [Fact]
    public async Task GivesTheTokenToAMethodThatAlsoWorksWithoutOne()
    {
        using var source = new CancellationTokenSource();
        var run = Timeout.Infinite.AsSeed()
            .Effect(Task.Delay)
            .Yield(source.Token);
        await source.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
    }

    [Fact]
    public async Task GivesTheTokenToAMethodInAnEnvelope()
    {
        using var source = new CancellationTokenSource();
        var run = new Delay()
            .Act(Timeout.Infinite, source.Token);
        await source.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => run);
    }

    [Fact]
    public async Task ReadsNoSeedInACancelledRun()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new AsSeed<int>(() =>
            {
                order.Add("read");
                return Task.FromResult(1);
            }).Yield(new CancellationToken(true))
        );
        Assert.Empty(order);
    }

    [Fact]
    public async Task RunsNoCraftInACancelledRun()
    {
        var tokens = new List<CancellationToken>();
        await Record.ExceptionAsync(() =>
            new Unchanged<int>(new TokenIgnoringEffect<int>(new NotedToken<int>(tokens)))
                .Yield(1, new CancellationToken(true))
        );
        Assert.Empty(tokens);
    }

    [Fact]
    public async Task RunsNoEffectInACancelledRun()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new InOrder<int>(order, "acted")
                .Act(1, new CancellationToken(true))
        );
        Assert.Empty(order);
    }

    [Fact]
    public async Task FiresNoTriggerInACancelledRun()
    {
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            new WrittenLine(order, "fired")
                .Fire(new CancellationToken(true))
        );
        Assert.Empty(order);
    }

    [Fact]
    public async Task MakesNoCaseFromAFailureInACancelledRun()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new AsUseCase<int, OneOf<int, string>>(seed =>
                seed.Craft(
                    new FailureAsCase<int, int, Exception, OneOf<int, string>>(
                        new Unchanged<int>(new BrokenAfter<int>(new CancelledRun<int>(source))),
                        value => value,
                        failure => failure.Message
                    )
                )
            ).Yield(1, source.Token)
        );
    }

    [Fact]
    public async Task RetriesNothingInACancelledRun()
    {
        using var source = new CancellationTokenSource();
        var tries = new List<int>();
        await Record.ExceptionAsync(() =>
            1.AsSeed()
                .CraftOrRetry(
                    new TokenIgnoringCraft<int, int>(
                        new Unchanged<int>(
                            new BrokenAfter<int>(
                                new InList<int>(tries)
                                    .Effect(new CancelledRun<int>(source))
                            )
                        )
                    ),
                    3
                ).Yield(source.Token)
        );
        Assert.Equal([1], tries);
    }

    [Fact]
    public async Task TakesBackEveryStepOfAReversibleSection()
    {
        using var source = new CancellationTokenSource();
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            1.AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(new InOrder<int>(order, "reserve"), new InOrder<int>(order, "release"))
                .Effect(new CancelledRun<int>(source), new InOrder<int>(order, "undo cancelled"))
                .Effect(new InOrder<int>(order, "charge"), new InOrder<int>(order, "refund"))
                .Settled()
                .Yield(source.Token)
        );
        Assert.Equal(["reserve", "undo cancelled", "release"], order);
    }

    [Fact]
    public async Task TakesBackASectionWhoseLastEffectIsCancelled()
    {
        using var source = new CancellationTokenSource();
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            1.AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(new InOrder<int>(order, "reserve"), new InOrder<int>(order, "release"))
                .Effect(new CancelledRun<int>(source))
                .Settled()
                .Yield(source.Token)
        );
        Assert.Equal(["reserve", "release"], order);
    }

    [Fact]
    public async Task TakesBackASectionWhoseLastCraftIsCancelled()
    {
        using var source = new CancellationTokenSource();
        var order = new List<string>();
        await Record.ExceptionAsync(() =>
            1.AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(new InOrder<int>(order, "reserve"), new InOrder<int>(order, "release"))
                .Craft(new Unchanged<int>(new CancelledRun<int>(source)))
                .Settled()
                .Yield(source.Token)
        );
        Assert.Equal(["reserve", "release"], order);
    }

    [Fact]
    public async Task GivesAReversalATokenThatIsNotCancelled()
    {
        using var source = new CancellationTokenSource();
        var tokens = new List<CancellationToken>();
        await Record.ExceptionAsync(() =>
            1.AsSeed()
                .Reversible(new Kept<ReversalFailure<int>>())
                .Effect(
                    new CancelledRun<int>(source),
                    new NotedToken<int>(tokens)
                ).Settled()
                .Yield(source.Token)
        );
        Assert.Equal([CancellationToken.None], tokens);
    }

    [Fact]
    public async Task ThrowsWhereTheRunIsCancelledInADrainedFlow()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new TokenIgnoringFlow<int>([1, 2], source.Cancel)
                .Drained()
                .Yield(source.Token)
        );
    }

    [Fact]
    public async Task ThrowsWhereTheRunIsCancelledBeforeTheLastValue()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new TokenIgnoringFlow<int>([1, 2], source.Cancel)
                .LastSpawned()
                .Yield(source.Token)
        );
    }

    [Fact]
    public async Task ThrowsWhereTheRunIsCancelledBeforeAMatch()
    {
        using var source = new CancellationTokenSource();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new TokenIgnoringFlow<int>([1, 2], source.Cancel)
                .Matching(_ => false)
                .FirstSpawned()
                .Yield(source.Token)
        );
    }

    [Fact]
    public async Task ThrowsWhereTheRunOfAnAnsweredOutcomeIsCancelled() => await
        Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            OneOf<int, string>.FromT0(1)
                .AsSeed()
                .Yield(number => number, text => text.Length, new CancellationToken(true))
        );
}
