using Eluvion.Craft;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class RetryingTests
{
    [Fact]
    public async Task YieldsWhatALaterAttemptMakes() =>
        Assert.Equal(
            7,
            await new Retrying<int, int>(new AfterFailures(2), 3)
                .Yield(7)
        );

    [Fact]
    public async Task ThrowsOnTheFailureOfTheLastAttempt() => await
        Assert.ThrowsAsync<SectionBroke>(() =>
            new Retrying<int, int>(new AfterFailures(3), 3)
                .Yield(7)
        );

    [Fact]
    public async Task TriesAsOftenAsItsAttempts()
    {
        var taken = new List<int>();
        await Record.ExceptionAsync(() =>
            new Retrying<int, int>(new AfterFailures(9, taken), 3)
                .Yield(7)
        );
        Assert.Equal([7, 7, 7], taken);
    }

    [Fact]
    public async Task TriesOnceWhereNothingFails()
    {
        var taken = new List<int>();
        await new Retrying<int, int>(new AfterFailures(0, taken), 3)
            .Yield(7);
        Assert.Equal([7], taken);
    }

    [Fact]
    public async Task TriesAgainAfterATimeout() =>
        Assert.Equal(
            7,
            await new Retrying<int, int>(
                new AfterFailures(2, new LateAnswerException()),
                3
            ).Yield(7)
        );

    [Fact]
    public async Task ThrowsACancellationOn() => await
        Assert.ThrowsAsync<OperationCanceledException>(() =>
            new Retrying<int, int>(
                new AfterFailures(1, new OperationCanceledException()),
                3
            ).Yield(7)
        );

    [Fact]
    public async Task TriesNoMoreAfterACancellation()
    {
        var taken = new List<int>();
        await Record.ExceptionAsync(() =>
            new Retrying<int, int>(
                new AfterFailures(1, taken, new OperationCanceledException()),
                3
            ).Yield(7)
        );
        Assert.Equal([7], taken);
    }
}
