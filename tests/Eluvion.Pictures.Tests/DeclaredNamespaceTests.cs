using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class DeclaredNamespaceTests
{
    [Fact]
    public void NamesTheNamespacesAroundItsOwnToo() =>
        Assert.Equal(
            "App.Posts",
            new DeclaredNamespace(
                new SourceNodes<ClassDeclarationSyntax>(
                    new ParsedSources(["namespace App { namespace Posts { public sealed class Post; } }"])
                ).Single()
            ).Str()
        );
}
