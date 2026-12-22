using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class NearestDeclarationMapTests
{
    [Fact]
    public void PutsAClassAroundTheNamespaceAheadOfOneBesideIt() =>
        Assert.Equal(
            ["App.Timelines", "App.Timelines.Deletion", "App.Posts"],
            new NearestDeclarationMap(
                new SourceDeclarationMap(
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
                    new NamespaceText(declared)
                        .Str()
                )
        );

    [Fact]
    public void KeepsTheOrderOfTheSourcesAmongClassesAsFarAway() =>
        Assert.Equal(
            ["Apia.Steps.Shared", "Eluvion"],
            new NearestDeclarationMap(
                new SourceDeclarationMap(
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
                    new NamespaceText(declared)
                        .Str()
                )
        );

    [Fact]
    public void HoldsNoDeclarationOfANameTheSourcesLack() =>
        Assert.Empty(
            new NearestDeclarationMap(
                new SourceDeclarationMap([]),
                "App.Timelines"
            )["UnknownTimeline"]
        );
}
