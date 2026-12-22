using Eluvion.Craft;
using Eluvion.Tests.Examples;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class FailureAsCaseTests
{
    [Fact]
    public async Task MakesACaseOfTheFailure() =>
        Assert.Equal<OneOf<int, string>>(
            "down",
            await new FailureAsCase<int, int, SectionBroke, OneOf<int, string>>(
                new AfterFailures(1),
                number => number,
                failure => failure.Message
            ).Yield(7)
        );

    [Fact]
    public async Task HoldsWhatTheCraftMakesWhereItPasses() =>
        Assert.Equal<OneOf<int, string>>(
            7,
            await new FailureAsCase<int, int, SectionBroke, OneOf<int, string>>(
                new AfterFailures(0),
                number => number,
                failure => failure.Message
            ).Yield(7)
        );

    [Fact]
    public async Task LetsAnotherExceptionPass() => await
        Assert.ThrowsAsync<InvalidOperationException>(() =>
            new FailureAsCase<int, int, SectionBroke, OneOf<int, string>>(
                new AfterFailures(1, new InvalidOperationException()),
                number => number,
                failure => failure.Message
            ).Yield(7)
        );
}
