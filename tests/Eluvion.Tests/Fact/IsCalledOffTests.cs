using Eluvion.Fact;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Fact;

public sealed class IsCalledOffTests
{
    [Fact]
    public void HoldsForACancellation() =>
        Assert.True(
            new IsCalledOff()
                .Holds(new OperationCanceledException())
        );

    [Fact]
    public async Task FailsForTheTimeoutOfAnHttpClient()
    {
        using var client = new HttpClient(new UnansweredRequests());
        client.Timeout = TimeSpan.FromMilliseconds(1);
        Assert.False(
            new IsCalledOff()
                .Holds(
                    await Assert.ThrowsAsync<TaskCanceledException>(() => client.GetAsync("http://shop.test"))
                )
        );
    }
}
