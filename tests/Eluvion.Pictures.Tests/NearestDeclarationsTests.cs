using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class NearestDeclarationsTests
{
    [Fact]
    public void PutsAClassAroundTheNamespaceAheadOfOneBesideIt() =>
        Assert.Equal(
            ["App.Timelines", "App.Timelines.Deletion", "App.Posts"],
            new NearestDeclarations<ClassDeclarationSyntax>(
                CSharpSyntaxTree.ParseText(
                    """
                    namespace App.Posts { public sealed class UnknownTimeline; }
                    namespace App.Timelines.Deletion { public sealed class UnknownTimeline; }
                    namespace App.Timelines { public sealed class UnknownTimeline; }
                    """
                ).GetRoot()
                    .DescendantNodes()
                    .OfType<ClassDeclarationSyntax>(),
                "App.Timelines.Posting"
            ).Select(declared =>
                new NamespaceText(declared)
                    .Str()
            )
        );
}
