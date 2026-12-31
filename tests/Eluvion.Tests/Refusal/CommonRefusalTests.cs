using Eluvion.Refusal;
using Xunit;

namespace Eluvion.Tests.Refusal;

public sealed class CommonRefusalTests
{
    [Theory]
    [InlineData(typeof(NoSuch))]
    [InlineData(typeof(NoSuch<int>))]
    [InlineData(typeof(Unacceptable))]
    [InlineData(typeof(Unacceptable<int>))]
    [InlineData(typeof(Forbidden))]
    [InlineData(typeof(Forbidden<int>))]
    [InlineData(typeof(Conflict))]
    [InlineData(typeof(Conflict<int>))]
    public void IsARefusal(Type refusal) =>
        Assert.True(
            refusal.IsAssignableTo(typeof(IRefusal))
        );
}
