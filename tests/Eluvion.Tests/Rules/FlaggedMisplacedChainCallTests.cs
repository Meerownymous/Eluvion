using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedMisplacedChainCallTests
{
    [Fact]
    public async Task ReportsElv21ForACallBehindAnotherOneInABrokenChain() =>
        Assert.Contains(
            "ELV21",
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    private int[] Numbers() => new[] { 1, 2 };

                    public int Value(int[] numbers)
                    {
                        return numbers.Where(n => n > 0).Distinct()
                            .Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv21ForACallBehindTheOneTheChainStartsWith() =>
        Assert.Contains(
            "ELV21",
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    private int[] Numbers() => new[] { 1, 2 };

                    public int Value(int[] numbers)
                    {
                        return Numbers().Distinct()
                            .Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv21ForADotDeeperThanOneLevel() =>
        Assert.Contains(
            "ELV21",
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    private int[] Numbers() => new[] { 1, 2 };

                    public int Value(int[] numbers)
                    {
                        return numbers.Distinct()
                                .Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAFirstCallOnTheLineOfItsReceiver() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    private int[] Numbers() => new[] { 1, 2 };

                    public int Value(int[] numbers)
                    {
                        return numbers.Distinct()
                            .Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAFirstCallOnALineOfItsOwn() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    private int[] Numbers() => new[] { 1, 2 };

                    public int Value(int[] numbers)
                    {
                        return numbers
                            .Distinct()
                            .Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAChainOnOneLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    private int[] Numbers() => new[] { 1, 2 };

                    public int Value(int[] numbers)
                    {
                        return numbers.Where(n => n > 0).Distinct().Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv21ForACallBesideTheConstructionABrokenChainStartsWith() =>
        Assert.Contains(
            "ELV21",
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers)
                    {
                        return new System.Collections.Generic.List<int>(numbers).Distinct()
                            .Count();
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAConstructionAloneOnTheFirstLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedChainCall(),
                """
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers)
                    {
                        return new System.Collections.Generic.List<int>(numbers)
                            .Distinct()
                            .Count();
                    }
                }
                """
            )
                .Yield()
        );
}
