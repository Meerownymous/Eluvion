using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class NearestDeclarationsTests
{
    [Fact]
    public void PutsAClassAroundTheNamespaceAheadOfOneBesideIt() =>
        Assert.Equal(
            ["App.Timelines", "App.Timelines.Deletion", "App.Posts"],
            new NearestDeclarations(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            """
                            namespace App.Posts { public sealed class UnknownTimeline; }
                            namespace App.Timelines.Deletion { public sealed class UnknownTimeline; }
                            namespace App.Timelines { public sealed class UnknownTimeline; }
                            """
                        ]
                    )
                ),
                "App.Timelines.Posting"
            )["UnknownTimeline"]
                .Select(declared =>
                    new DeclaredNamespace(declared)
                        .Str()
                )
        );

    [Fact]
    public void KeepsTheOrderOfTheSourcesAmongClassesAsFarAway() =>
        Assert.Equal(
            ["Apia.Steps.Shared", "Eluvion"],
            new NearestDeclarations(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            "namespace Apia.Steps.Shared; public sealed class Committed;",
                            "namespace Eluvion; public sealed class Committed;"
                        ]
                    )
                ),
                "App.Timelines"
            )["Committed"]
                .Select(declared =>
                    new DeclaredNamespace(declared)
                        .Str()
                )
        );

    [Fact]
    public void HoldsNoDeclarationOfANameTheSourcesLack() =>
        Assert.Empty(
            new NearestDeclarations(
                new SourceDeclarations([]),
                "App.Timelines"
            )["UnknownTimeline"]
        );

    [Fact]
    public void KeepsTheOrderOfClassesNestedInDifferentOnes() =>
        Assert.Equal(
            ["(string Label)", "(Guid PostId)"],
            new NearestDeclarations(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            """
                            namespace App;
                            public sealed class PostTagging { public sealed record Wish(string Label); }
                            public sealed class PostDeletion
                            {
                                /// <summary>The post to delete.</summary>
                                public sealed record Wish(Guid PostId);
                            }
                            """
                        ]
                    )
                ),
                "App"
            )["Wish"]
                .AsMapped(declared => $"{declared.ParameterList}")
        );
}
