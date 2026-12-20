using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;
using Xunit;

namespace Eluvion.Tests.Craft;

public sealed class UnchangedTests
{
    [Fact]
    public async Task Yield_WithEffect_ReturnsInput() =>
        Assert.Equal(
            42,
            await new Unchanged<int>(
                new AsEffect<int>(_ => { })
            ).Yield(42)
        );

    [Fact]
    public async Task Yield_WithEffect_ActsOnTheInput()
    {
        var seen = 0;
        await new Unchanged<int>(
            new AsEffect<int>(value => seen = value)
        ).Yield(42);
        Assert.Equal(42, seen);
    }

    [Fact]
    public async Task Yield_WithTrigger_FiresAndReturnsInput()
    {
        var called = false;
        Assert.Equal(
            (42, true),
            (
                await new Unchanged<int>(
                    new AsTrigger(() => called = true)
                ).Yield(42),
                called
            )
        );
    }

    [Fact]
    public async Task Craft_TransformsAfterActing()
    {
        var seen = 0;
        Assert.Equal(
            (43, 42),
            (
                await new Unchanged<int>(
                    new AsEffect<int>(value => seen = value)
                ).Craft(
                    new AsCraft<int, int>(x => x + 1)
                ).Yield(42),
                seen
            )
        );
    }
}
