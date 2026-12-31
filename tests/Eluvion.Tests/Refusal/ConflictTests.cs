using Eluvion.Refusal;
using Xunit;

namespace Eluvion.Tests.Refusal;

public sealed class ConflictTests
{
    [Fact]
    public void HasAnEmptyTextIfItIsMadeWithoutAReason() =>
        Assert.Equal(
            "",
            new Conflict()
                .Content()
        );
}
