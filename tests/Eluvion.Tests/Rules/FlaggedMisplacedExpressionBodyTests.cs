using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedMisplacedExpressionBodyTests
{
    [Fact]
    public async Task ReportsElv23ForAnArrowBeginningALine() =>
        Assert.Contains(
            "ELV23",
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public int Value()
                        => 1;
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv23ForAnAwaitBelowItsArrow() =>
        Assert.Contains(
            "ELV23",
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public async Task<int> Value() =>
                        await Task.FromResult(1);
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv23ForABrokenChainBeginningBehindTheArrow() =>
        Assert.Contains(
            "ELV23",
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public int Value(int[] numbers) => numbers.Distinct()
                        .Count();
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv23ForABrokenConditionalBeginningBehindTheArrow() =>
        Assert.Contains(
            "ELV23",
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public int Value(bool empty) => empty
                        ? 0
                        : 1;
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAnExpressionBelowItsArrow() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public int Value(int[] numbers) =>
                        numbers.Distinct()
                            .Count();
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAnAwaitBesideItsArrow() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public async Task<int> Value() => await
                        Task.FromResult(1);
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForACallWhoseArgumentsSpanLines() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public int Value() => System.Math.Max(
                        1,
                        2
                    );
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAMemberOnOneLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedMisplacedExpressionBody(),
                """
                using System.Linq;
                using System.Threading.Tasks;

                public class Sum
                {
                    public int Value() => 1;
                }
                """
            )
                .Yield()
        );
}
