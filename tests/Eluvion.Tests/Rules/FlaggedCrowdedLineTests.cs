using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedCrowdedLineTests
{
    [Fact]
    public async Task ReportsElv24ForASecondCallOnTheLineOfTheFirst() =>
        Assert.Contains(
            "ELV24",
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) =>
                        numbers.Distinct().Count();
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv24ForACallBesideTheConstructionItFollows() =>
        Assert.Contains(
            "ELV24",
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) =>
                        new System.Collections.Generic.List<int>(numbers).IndexOf(1);
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv24ForACallHoldingACallOnOneLine() =>
        Assert.Contains(
            "ELV24",
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int a, int b) =>
                        Math.Abs(Math.Max(a, b));
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv24ForAnArgumentBesideOneThatHoldsAStep() =>
        Assert.Contains(
            "ELV24",
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int a, int b) =>
                        Math.Max(a,
                            Math.Abs(b)
                        );
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv24ForACrowdedBodyBesideItsArrow() =>
        Assert.Contains(
            "ELV24",
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public Func<int[], int> Value() =>
                        Sum => Math.Abs(Math.Max(1, 2));
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForOneCallBehindItsReceiver() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) => numbers.Count();
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForACallHoldingCallsWithoutArguments() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) => Math.Abs(numbers.Count());
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForATargetTypedConstructionOfValuesAsAnArgument() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    private int First(System.Collections.Generic.List<int> numbers) => numbers[0];

                    public int Value(int[] numbers) => First(new(numbers));
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForALambdaHoldingOneCall() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) => numbers.Count(number => Math.Abs(number) > 1);
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForOneStepForEachLine() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) =>
                        Math.Abs(
                            numbers.Where(number => number > 0)
                                .Count()
                        );
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForALambdaOnTheLineOfTheCallItIsAloneIn() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public int Value(int[] numbers) =>
                        numbers.Sum(number =>
                            Math.Abs(
                                Math.Max(number, 0)
                            )
                        );
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForCallsInsideAnInterpolation() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System;
                using System.Linq;

                public class Sum
                {
                    public string Value(int[] numbers) => $"{numbers.Distinct().Count()}";
                }
                """
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv24ForACrowdedSourceBesideTheLoopItFeeds() =>
        Assert.Contains(
            "ELV24",
            await new Diagnosed(
                new FlaggedCrowdedLine(),
                """
                using System.Linq;

                public class Sum
                {
                    public void Value(int[] numbers)
                    {
                        foreach (var number in numbers.Distinct()
                            .Reverse()
                        )
                        {
                        }
                    }
                }
                """
            )
                .Yield()
        );
}
