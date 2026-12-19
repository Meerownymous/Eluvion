using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedCastTests
{
    [Fact]
    public async Task ReportsElv15ForAReferenceCast() =>
        Assert.Equal<string>(
            ["ELV15"],
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { string Text(object given) => (string)given; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv15ForAs() =>
        Assert.Equal<string>(
            ["ELV15"],
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { string? Text(object given) => given as string; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForANumericConversion() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { int Narrowed(long given) => (int)given; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForALambdaGivenADelegateType() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { System.Func<int> Counted() => (System.Func<int>)(() => 42); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv15ForUnboxing() =>
        Assert.Equal<string>(
            ["ELV15"],
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { int Number(object given) => (int)given; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForALambdaGivenAWiderDelegateType() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { System.Func<object> Texted() => (System.Func<object>)(() => \"text\"); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAMethodGivenADelegateType() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedCast(),
                "class Used { object Text() => \"text\"; System.Func<object> Texted() => (System.Func<object>)Text; }"
            )
                .Yield()
        );
}
