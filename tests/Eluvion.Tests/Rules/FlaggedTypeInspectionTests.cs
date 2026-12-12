using Eluvion.Rules;
using Eluvion.Tests.Examples;
using Xunit;

namespace Eluvion.Tests.Rules;

public sealed class FlaggedTypeInspectionTests
{
    [Fact]
    public async Task ReportsElv16ForATypeTest() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { bool Texts(object given) => given is string; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForATypeTestThatNamesTheValue() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { int Length(object given) => given is string text ? text.Length : 0; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForIsNull() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { bool Absent(string? given) => given is null; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForASwitchOnAType() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { string Named(object given) => given switch { string => \"text\", _ => \"other\" }; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForGetType() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { string Named(object given) => given.GetType().Name; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForNameof() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { string Named() => nameof(Used); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForACaseOnAType() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { string Named(object given) { switch (given) { case string: return \"text\"; "
                    + "default: return \"other\"; } } }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForIsFalse() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { bool Denied(bool given) => given is false; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForAPatternThatNamesATypeAndAProperty() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { bool Blank(object given) => given is System.Exception { Message: \"\" }; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForAPatternOnAPropertyAlone() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { bool Blank(string given) => given is { Length: 0 }; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForATypeLookedUpByName() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { System.Type? Named(string given) => System.Type.GetType(given); }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsElv16ForAPatternThatNamesAPredefinedTypeAndAProperty() =>
        Assert.Equal<string>(
            ["ELV16"],
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { bool Blank(object given) => given is string { Length: 0 }; }"
            )
                .Yield()
        );

    [Fact]
    public async Task ReportsNothingForTypeof() =>
        Assert.Empty(
            await new Diagnosed(
                new FlaggedTypeInspection(),
                "class Used { System.Type Named() => typeof(Used); }"
            )
                .Yield()
        );
}
