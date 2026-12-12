using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedMisplacedConditionalSignTests
{
    [Fact]
    public async Task ReportsElv22ForAQuestionMarkBehindTheCondition() =>
        Assert.Contains(
            "ELV22",
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return empty ? 0
                            : 1;
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv22ForAColonBehindTheFirstArm() =>
        Assert.Contains(
            "ELV22",
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return empty
                            ? 0 : 1;
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv22ForSignsLevelWithTheConditionsLine() =>
        Assert.Contains(
            "ELV22",
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return empty
                        ? 0
                        : 1;
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForSignsOneLevelUnderTheCondition() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return empty
                            ? 0
                            : 1;
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForSignsTwoLevelsUnderABrokenChain() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return numbers
                            .Distinct()
                            .Count() > 0
                                ? 1
                                : 0;
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAConditionalInsideTheArmOfAnother() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return empty
                            ? 0
                            : numbers.Length > 1
                                ? 2
                                : 1;
                    }
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAConditionalOnOneLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedConditionalSign(),
                """
                using System.Linq;

                public class Sign
                {
                    public int Value(int[] numbers, bool empty)
                    {
                        return empty ? 0 : 1;
                    }
                }
                """
            )
                .Yield()
        );
}
