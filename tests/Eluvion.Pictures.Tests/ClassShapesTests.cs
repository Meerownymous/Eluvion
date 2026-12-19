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
    public void ShapesAClassByTheEnvelopeItWears() =>
        Assert.Equal(
            "IEffect",
            (string?)Shapes(["InRepo"])[0]?[1]
        );

    [Fact]
    public void ShapesACaseOnTheValueAsACraft() =>
        Assert.Equal(
            "ICraft",
            (string?)Shapes(["BlankPost"])[0]?[1]
        );

    [Fact]
    public void WritesTheInterfaceOfTheTypesItIsOf() =>
        Assert.Equal(
            "ICraft<Post, Refusal>",
            (string?)Shapes(["BlankPost"])[0]?[8]
        );

    [Fact]
    public void WritesTheTypeParametersOfTheClass() =>
        Assert.Equal(
            "Committed<T, TRefusal>",
            (string?)new ClassShapes(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);")
                ],
                new Docs([])
            )
                .Of(["Committed"])[0]?[7]
        );

    [Fact]
    public void WritesTheClassOfTheTypesTheUseCaseMakesItOf() =>
        Assert.Equal(
            ["Committed<Post, NoSuchPost, Unacceptable>", "ICraft<Post, OneOf<Post, NoSuchPost, Unacceptable>>"],
            new ClassShapes(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);
                        public sealed class Committed<T, TRefusal1, TRefusal2>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal1, TRefusal2>>(_ => default);
                        """
                    )
                ],
                new Docs([])
            )
                .Of(["Committed"], ["await new Wished(wish)", ".Craft(new Committed<Post, NoSuchPost, Unacceptable>(branch))"])
                .Take(1)
                .SelectMany(shape =>
                    Enumerable.Range(7, 2)
                        .Select(at => (string?)shape?[at])
                )
        );

    [Fact]
    public void WritesTheSwitchOfARefusalOfTheValueOfTheSeedAndTheOutcome() =>
        Assert.Equal(
            ["CraftSwitch<Tag, OneOf<Tag, Unacceptable>>", "ICraft<Tag, OneOf<Tag, Unacceptable>>"],
            Switched(
                """
                public sealed class WishedTag(Wish wish) : SeedEnvelope<Tag>(() => new Tag());
                public sealed class UnlabelledTag(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, () => new Unacceptable());
                """,
                ["await new WishedTag(wish)", ".VerifiedAgainst(new UnlabelledTag(wish))"]
            )
        );

    [Fact]
    public void WritesTheSwitchOfARefusalOfTheValueTheRefusalSees() =>
        Assert.Equal(
            ["CraftSwitch<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>", "ICraft<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>"],
            Switched(
                "public sealed class UnknownPost(Guid id) : CaseEnvelope<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost());",
                ["await new RecalledEntity<Post>(recall, id)", ".VerifiedAgainst(new UnknownPost(id))"]
            )
        );

    [Fact]
    public void TakesOfClassesOfOneNameTheOneBesideTheUseCase() =>
        Assert.Equal(
            "ISeed<OneOf<Like, NoSuchPost>>",
            (string?)new ClassShapes(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace Discussion.Comments;
                        public sealed class UnknownPost(Guid id) : CaseEnvelope<OneOf<Post, NotFound>, OneOf<Comment, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost());
                        """
                    ),
                    CSharpSyntaxTree.ParseText(
                        """
                        namespace Discussion.Liking;
                        public sealed class UnknownPost(IBranch branch, Guid id) : CaseEnvelope<OneOf<Like, NoSuchPost>>(() => true, () => new NoSuchPost());
                        public sealed class PostLiking(Wish wish) : SeedEnvelope<OneOf<Like, NoSuchPost>>(new WishedLike(wish));
                        """
                    )
                ],
                new Docs([])
            )
                .Of(["UnknownPost"], [], "PostLiking")[0]?[8]
        );

    private static IEnumerable<string?> Switched(string sources, string[] code)
    {
        SyntaxTree[] trees = [
            CSharpSyntaxTree.ParseText(sources)
        ];
        return new ClassShapes(
            trees,
            new Docs(trees)
        )
            .Of([], code)
            .Where(shape => (string?)shape?[0] == "CraftSwitch")
            .SelectMany(shape =>
                Enumerable.Range(7, 2)
                    .Select(at => (string?)shape?[at])
            );
    }

    [Fact]
    public void TakesWhatTheConstructorTakes() =>
        Assert.Equal(
            """["Store repo","Log log"]""",
            Shapes(["InRepo"])[0]?[3]
                ?.ToJsonString()
        );

    [Fact]
    public void LeavesOutWhatIsNoStep() =>
        Assert.Equal(
            ["BlankPost"],
            Shapes(["Refusal", "BlankPost", "Unknown"])
                .Select(shape => (string?)shape?[0])
        );

    private static System.Text.Json.Nodes.JsonArray Shapes(string[] names)
    {
        SyntaxTree[] trees = [
            CSharpSyntaxTree.ParseText(SOURCES)
        ];
        return new ClassShapes(
            trees,
            new Docs(trees)
        )
            .Of(names);
    }
}
