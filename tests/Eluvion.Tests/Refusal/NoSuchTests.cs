using Eluvion.Refusal;
using OneOf;
using Xunit;

namespace Eluvion.Tests.Refusal;

public sealed class NoSuchTests
{
    [Fact]
    public void StaysApartFromOneWithOtherContent() =>
        Assert.Equal(
            "order",
            OneOf<NoSuch<int>, NoSuch<Guid>>.FromT1(new NoSuch<Guid>(Guid.NewGuid()))
                .Match(customer => "customer", order => "order")
        );
}
