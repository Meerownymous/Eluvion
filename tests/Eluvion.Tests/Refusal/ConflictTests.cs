using Eluvion.Refusal;
using Xunit;

namespace Eluvion.Tests.Refusal;

public sealed class ConflictTests
{
    [Fact]
    public void SaysWithoutAReasonThatSomebodyElseWasFaster() =>
        Assert.Equal(
            "Somebody else changed the data in the meantime.",
            new Conflict()
                .Content()
        );
}
