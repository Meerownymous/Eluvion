using Xunit;
using Eluvion.Seed;

namespace Eluvion.Tests.Seed
{
    public sealed class SeedSwitchTests
    {
        [Fact]
        public async Task Yield_FirstConditionTrue_ReturnsFirst() =>
            Assert.Equal(
                1,
                await new SeedSwitch<int>(
                    (() => true, () => 1),
                    (() => true, () => 2)
                )
                    .Yield()
            );

        [Fact]
        public async Task Yield_FirstConditionFalse_ReturnsSecond() =>
            Assert.Equal(
                2,
                await new SeedSwitch<int>(
                    (() => false, () => 1),
                    (() => true,  () => 2)
                )
                    .Yield()
            );

        [Fact]
        public async Task Yield_WithISeed_ReturnsValue() =>
            Assert.Equal(
                42,
                await new SeedSwitch<int>(
                    (() => true, new AsSeed<int>(42))
                )
                    .Yield()
            );

        [Fact]
        public async Task Yield_NoMatchingCondition_ThrowsInvalidOperationException() => await Assert.ThrowsAsync<InvalidOperationException>(() =>
            new SeedSwitch<int>((() => false, () => 0))
                .Yield()
        );

        [Fact]
        public async Task Yield_WithValues_ReturnsSecond() =>
            Assert.Equal(
                7,
                await new SeedSwitch<int>(
                    (() => false, 1),
                    (() => true,  7)
                )
                    .Yield()
            );

        [Fact]
        public async Task Yield_WithCaseListOfSeeds_ReturnsSecond() =>
            Assert.Equal(
                9,
                await new SeedSwitch<int>(
                    new List<(Func<bool> condition, ISeed<int> seed)>
                    {
                        (() => false, new AsSeed<int>(8)),
                        (() => true,  new AsSeed<int>(9))
                    }
                )
                    .Yield()
            );

        [Fact]
        public async Task Yield_WithCaseListOfAsSeeds_ReturnsSecond() =>
            Assert.Equal(
                5,
                await new SeedSwitch<int>(
                    new List<(Func<bool> condition, AsSeed<int> seed)>
                    {
                        (() => false, new AsSeed<int>(4)),
                        (() => true,  new AsSeed<int>(5))
                    }
                )
                    .Yield()
            );

        [Fact]
        public async Task Yield_RechecksConditionOnEveryYield()
        {
            var takeFirst = true;
            var seed = new SeedSwitch<int>(
                (() => takeFirst, () => 1),
                (() => true, () => 2)
            );
            var before = await seed.Yield();
            takeFirst = false;
            Assert.Equal((1, 2), (before, await seed.Yield()));
        }
    }
}
