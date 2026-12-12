using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ClassShapesTests
{
    private const string SOURCES = """
        /// <summary>An effect that adds the post it is given to the given repo.</summary>
        public sealed class InRepo(Store repo, Log log) : EffectEnvelope<Post>(_ => { });
        /// <summary>The post refused where it has no title.</summary>
        public sealed class BlankPost(Wish wish) : CaseEnvelope<Post, Refusal>(new AsCase<Post, Refusal>(_ => true, _ => new Refusal()));
        public sealed record Refusal();
        """;

    [Fact]
    public void ShapesAClassByTheEnvelopeItWears()
        => Assert.Equal("IEffect", (string?)Shapes(["InRepo"])[0]![1]);

    [Fact]
    public void ShapesACaseOnTheValueAsACraft()
        => Assert.Equal("ICraft", (string?)Shapes(["BlankPost"])[0]![1]);

    [Fact]
    public void WritesTheInterfaceOfTheTypesItIsOf()
        => Assert.Equal("ICraft<Post, Refusal>", (string?)Shapes(["BlankPost"])[0]![8]);

    [Fact]
    public void WritesTheTypeParametersOfTheClass()
        => Assert.Equal(
            "Committed<T, TRefusal>",
            (string?)new ClassShapes(
                [CSharpSyntaxTree.ParseText("public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);")],
                new Docs([])
            ).Of(["Committed"])[0]![7]
        );

    [Fact]
    public void WritesTheClassOfTheTypesTheUseCaseMakesItOf()
        => Assert.Equal(
            ["Committed<Post, NoSuchPost, Unacceptable>", "ICraft<Post, OneOf<Post, NoSuchPost, Unacceptable>>"],
            new ClassShapes(
                [
                    CSharpSyntaxTree.ParseText("""
                        public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);
                        public sealed class Committed<T, TRefusal1, TRefusal2>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal1, TRefusal2>>(_ => default);
                        """)
                ],
                new Docs([])
            ).Of(["Committed"], ["await new Wished(wish)", ".Craft(new Committed<Post, NoSuchPost, Unacceptable>(branch))"])[0]!
                .AsArray().Skip(7).Select(type => (string?)type)
        );

    [Fact]
    public void TakesWhatTheConstructorTakes()
        => Assert.Equal(
            ["Store repo", "Log log"],
            Shapes(["InRepo"])[0]![3]!.AsArray().Select(parameter => (string?)parameter)
        );

    [Fact]
    public void LeavesOutWhatIsNoStep()
        => Assert.Equal(["BlankPost"], Shapes(["Refusal", "BlankPost", "Unknown"]).Select(shape => (string?)shape![0]));

    private static System.Text.Json.Nodes.JsonArray Shapes(string[] names)
    {
        SyntaxTree[] trees = [CSharpSyntaxTree.ParseText(SOURCES)];
        return new ClassShapes(trees, new Docs(trees)).Of(names);
    }
}
