using Eluvion.Tests.Examples;
using Eluvion.UseCase;
using Xunit;

namespace Eluvion.Tests.UseCase;

public sealed class UseCaseSmartsTests
{
    [Fact]
    public async Task Yield_TakesTheWishAsATargetTypedNew() =>
        Assert.Equal(
            "2 Tea",
            await new PieceCounting()
                .Yield(new("Tea", 2))
        );
}
