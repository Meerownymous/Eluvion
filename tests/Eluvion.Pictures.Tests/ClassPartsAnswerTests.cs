using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ClassPartsAnswerTests
{
    [Theory]
    [InlineData("public sealed class Kept(Store repo);", "public sealed class Kept { public int Posts() => 1; }")]
    [InlineData("public sealed partial class Kept(Store repo);", "public sealed partial class Kept { public int Posts() => 1; }")]
    [InlineData("public sealed record Kept(Store repo);", "public sealed class Kept { public int Posts() => 1; }")]
    public async Task TakesTheClassOfTheSourcesAloneWhereALibraryHasOneOfItsFullName(string declared, string ofLibrary) =>
        Assert.Equal(
            [declared],
            (
                await new PartsOfKept($"namespace Steps {{ {declared} }}", $"namespace Steps {{ {ofLibrary} }}")
                    .Yield()
            ).AsMapped(part => $"{part}")
        );

    [Fact]
    public async Task FindsAClassThatALibraryAloneDeclares() =>
        Assert.Equal(
            ["public sealed class Kept(Store repo);"],
            (
                await new PartsOfKept("namespace Steps { public sealed class Lost; }", "namespace Steps { public sealed class Kept(Store repo); }")
                    .Yield()
            ).AsMapped(part => $"{part}")
        );

    [Fact]
    public void FindsTheClassThatCodeOfALibraryMeans()
    {
        var library = new SourceCompilation(
            "Library",
            new ParsedSources(
                [
                    "namespace Steps; public sealed class Kept(Store repo); public sealed class Keeping(Store repo) : TriggerEnvelope(new Kept(repo));"
                ]
            )
        ).Value();
        Assert.Equal(
            ["public sealed class Kept(Store repo);"],
            new ClassPartsAnswer(
                new SourceCompilation("App", [], library)
                    .Value()
            ).Of(
                new SourceNodes<ObjectCreationExpressionSyntax>(library.SyntaxTrees)
                    .Single()
            ).AsMapped(part => $"{part}")
        );
    }

    [Fact]
    public async Task HasNoPartOfAClassThatNoSourceDeclares() =>
        Assert.Empty(
            await new PartsOfKept("namespace Steps { public sealed class Lost; }", "namespace Other { public sealed class Kept(Store repo); }")
                .Yield()
        );
}
