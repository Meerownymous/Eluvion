using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Reversible;

public sealed class ReachedValueEnvelopeTests
{
    [Fact]
    public void Value_IsThatOfTheWrappedOne() =>
        Assert.Equal(
            3,
            new BookedValue(3, new List<string>())
                .Value()
        );

    [Fact]
    public async Task Reversal_TakesBackWhatTheWrappedOneDoes()
    {
        var ledger = new List<string>();
        await new BookedValue(3, ledger)
            .Reversal()
            .Fire();
        Assert.Equal(["unbook"], ledger);
    }
}
