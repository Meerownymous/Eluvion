using Eluvion.Seed;
using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Xunit;

namespace Eluvion.Tests.UseCase;

public sealed class UseCaseEnvelopeTests
{
    [Fact]
    public async Task Outcome_GivesWhatItsChainEndsIn() =>
        Assert.Equal(
            6,
            await new NumberDoubling()
                .Outcome(3.AsSeed())
        );

    [Fact]
    public async Task Outcome_GivesTheRefusalThatAnswersInItsSection() =>
        Assert.Equal(
            "negative",
            await new NumberSigning()
                .Yield(-3)
        );
}
