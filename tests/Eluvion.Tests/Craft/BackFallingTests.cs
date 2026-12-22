using Eluvion.Craft;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class BackFallingTests
{
    [Fact]
    public async Task YieldsTheGivenValueWhereTheCraftThrows() =>
        Assert.Equal(
            0,
            await new BackFalling<int, int>(new AfterFailures(1), () => 0)
                .Yield(7)
        );

    [Fact]
    public async Task HandsTheFallbackTheValueTheCraftTook() =>
        Assert.Equal(
            14,
            await new BackFalling<int, int>(new AfterFailures(1), new Doubled())
                .Yield(7)
        );

    [Fact]
    public async Task YieldsWhatTheCraftMakesWhereItPasses() =>
        Assert.Equal(
            7,
            await new BackFalling<int, int>(new AfterFailures(0), new Doubled())
                .Yield(7)
        );

    [Fact]
    public async Task FallsBackAfterATimeout() =>
        Assert.Equal(
            14,
            await new BackFalling<int, int>(
                new AfterFailures(1, new LateAnswerException()),
                new Doubled()
            ).Yield(7)
        );

    [Fact]
    public async Task LeavesACancellationAlone() => await
        Assert.ThrowsAsync<OperationCanceledException>(() =>
            new BackFalling<int, int>(
                new AfterFailures(1, new OperationCanceledException()),
                new Doubled()
            ).Yield(7)
        );

    [Fact]
    public async Task FallsBackAfterTheLastAttempt() =>
        Assert.Equal(
            14,
            await new BackFalling<int, int>(
                new Retrying<int, int>(new AfterFailures(3), 3),
                new Doubled()
            ).Yield(7)
        );
}
