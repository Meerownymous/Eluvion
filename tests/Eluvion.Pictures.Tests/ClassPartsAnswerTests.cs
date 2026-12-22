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
                await new FoundDeclarations($"namespace Steps {{ {declared} }}", $"namespace Steps {{ {ofLibrary} }}")
                    .Yield()
            ).AsMapped(part => $"{part}")
        );

    [Fact]
    public async Task FindsAClassThatALibraryAloneDeclares() =>
        Assert.Equal(
            ["public sealed class Kept(Store repo);"],
            (
                await new FoundDeclarations("namespace Steps { public sealed class Lost; }", "namespace Steps { public sealed class Kept(Store repo); }")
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
            await new FoundDeclarations("namespace Steps { public sealed class Lost; }", "namespace Other { public sealed class Kept(Store repo); }")
                .Yield()
        );

    [Theory]
    [InlineData("Store repo, int tries = 3", "new Kept(repo)")]
    [InlineData("Store repo, int tries = 3, int waits = 5", "new Kept(repo, waits: 9)")]
    [InlineData("Store repo, params Tag[] tags", "new Kept(repo)")]
    [InlineData("Store repo, params Tag[] tags", "new Kept(repo, first, second)")]
    public async Task FindsTheClassWhoseHeadTakesTheArguments(string head, string made) =>
        Assert.Equal(
            [$"public sealed class Kept({head});"],
            (
                await new FoundDeclarations(made, $"namespace Steps {{ public sealed class Kept({head}); }}", "")
                    .Yield()
            ).AsMapped(part => $"{part}")
        );

    [Theory]
    [InlineData("Store repo", "new Kept()")]
    [InlineData("Store repo", "new Kept(repo, tag)")]
    [InlineData("Store repo", "new Kept(tag: tag)")]
    [InlineData("Store repo, Tag tag, int tries = 3", "new Kept(repo)")]
    public async Task HasNoPartWhereTheHeadTakesOtherArguments(string head, string made) =>
        Assert.Empty(
            await new FoundDeclarations(made, $"namespace Steps {{ public sealed class Kept({head}); }}", "")
                .Yield()
        );

    [Fact]
    public async Task FindsAnInternalClassOfALibrary() =>
        Assert.Equal(
            ["internal sealed class Kept(Store repo);"],
            (
                await new FoundDeclarations("", "namespace Steps { internal sealed class Kept(Store repo); }")
                    .Yield()
            ).AsMapped(part => $"{part}")
        );

    [Fact]
    public async Task TakesAClassThatIsReadTwiceOnce() =>
        Assert.Equal(
            ["public sealed class Kept(Store repo);"],
            (
                await new FoundDeclarations("", "namespace Steps { public sealed class Kept(Store repo); } namespace Steps { public sealed class Kept(Store repo); }")
                    .Yield()
            ).AsMapped(part => $"{part}")
        );
}
