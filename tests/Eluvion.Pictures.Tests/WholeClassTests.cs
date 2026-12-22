using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class WholeClassTests
{
    [Fact]
    public void HoldsTheMembersOfEveryPart() =>
        Assert.Equal(
            ["public int Likes() => 1;", "public int Tags() => 2;"],
            new WholeClass(
                new SourceNodes<TypeDeclarationSyntax>(
                    new ParsedSources(
                        [
                            "public sealed partial class Post { public int Likes() => 1; }",
                            "public sealed partial class Post { public int Tags() => 2; }"
                        ]
                    )
                )
            ).Value()
                .Members
                .AsMapped(member => $"{member}")
        );
}
