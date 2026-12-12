using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UseCaseChainsTests
{
    private const string USE_CASE = """
        /// <summary>A post taken from the given body and stored.</summary>
        public sealed class PostCreation(string body, Store repo) : SeedEnvelope<Post>(
            new SeedFromJson<Command>(body)
                .Craft(new AsPost())
                .Effect(new InRepo<Post>(repo), new OutOfRepo(repo))
                .Trigger(new Published(bus))
        );
        /// <summary>An effect that adds the post it is given to the given repo.</summary>
        public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });
        """;

    [Fact]
    public void ReadsTheRingsOfAUseCase() =>
        Assert.Equal(
            ["SeedFromJson", "AsPost", "InRepo", "Published"],
            Chain()["s"]!
                .AsArray()
                .Select(ring => (string?)ring!["n"])
        );

    [Fact]
    public void ReadsTheReversalOfAnEffect() => Assert.Equal("OutOfRepo", (string?)Chain()["s"]![2]!["back"]);

    [Fact]
    public void DescribesARingByItsDocComment() => Assert.Equal("An effect that adds the post it is given to the given repo.", (string?)Chain()["s"]![2]!["doc"]!["txt"]);

    [Fact]
    public void KeepsTheLinesOfARing() =>
        Assert.Equal(
            ".VerifiedAgainst(\n    new UnknownPost(branch, wish.PostId),\n    new UnlabelledTag(wish)\n)",
            (string?)Laid()["s"]![1]!["c"]
        );

    [Fact]
    public void KeepsTheLinesOfTheSeed() =>
        Assert.Equal(
            "await new Tagged(wish.PostId)\n    .AsSeed()",
            (string?)Laid()["s"]![0]!["c"]
        );

    [Fact]
    public void ReadsTheRefusalsAsOneRing() =>
        Assert.Equal(
            ["WishedPost", "VerifiedAgainst", "InRepo"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : SeedEnvelope<Post>(new WishedPost(wish).VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish)).Effect(new InRepo<Post>(repo)));")
                ],
                new Docs([])
            )
                .All()["Posting"]["s"]!
                .AsArray()
                .Select(ring => (string?)ring!["n"])
        );

    [Fact]
    public void ReadsEveryValueTheUseCaseCanYield() =>
        Assert.Equal(
            ["Post", "NoSuchTimeline", "Stale"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : SeedEnvelope<OneOf<Post, NoSuchTimeline, Apia.Stale>>(new WishedPost(wish).Effect(new InRepo<Post>(repo)));")
                ],
                new Docs([])
            )
                .All()["Posting"]["yields"]!
                .AsArray()
                .Select(value => (string?)value)
        );

    [Fact]
    public void WritesAListTheUseCaseCanYieldAsWhatItHolds() =>
        Assert.Equal(
            ["Comment[]", "NoSuchPost"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Comments(Wish wish) : SeedEnvelope<OneOf<IReadOnlyList<Comment>, NoSuchPost>>(new WishedComments(wish).Effect(new Logged(log)));")
                ],
                new Docs([])
            )
                .All()["Comments"]["yields"]!
                .AsArray()
                .Select(value => (string?)value)
        );

    [Fact]
    public void ReadsTheClassesTheChainMakes() =>
        Assert.Equal(
            ["WishedPost", "BlankPost", "HeldTitle", "InRepo"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : SeedEnvelope<Post>(new WishedPost(wish).VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish)).Effect(new InRepo<Post>(repo)));")
                ],
                new Docs([])
            )
                .All()["Posting"]["uses"]!
                .AsArray()
                .Select(use => (string?)use)
        );

    [Fact]
    public void ReadsAUseCaseThatAwaitsItsChain() =>
        Assert.Equal(
            ["id", "Loaded"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Reading(int id) : SeedEnvelope<Post>(async () => await id.AsSeed().Craft(new Loaded()).Yield());")
                ],
                new Docs([])
            )
                .All()["Reading"]["s"]!
                .AsArray()
                .Select(ring => (string?)ring!["n"])
        );

    private static System.Text.Json.Nodes.JsonObject Chain()
    {
        SyntaxTree[] trees = [
            CSharpSyntaxTree.ParseText(USE_CASE)
        ];
        return new UseCaseChains(
            trees,
            new Docs(trees)
        )
            .All()["PostCreation"];
    }

    // a use case laid out by the layout rules, its chain broken at every call
    private static System.Text.Json.Nodes.JsonObject Laid() =>
        new UseCaseChains(
            [
                CSharpSyntaxTree.ParseText(
                    """
                    public sealed class Tagging(Wish wish, IBranch branch) : SeedEnvelope<Tag>(
                        new Tagged(wish.PostId)
                            .AsSeed()
                            .VerifiedAgainst(
                                new UnknownPost(branch, wish.PostId),
                                new UnlabelledTag(wish)
                            )
                            .Effect(
                                new InBranch<Tag>(branch)
                            )
                    );
                    """
                )
            ],
            new Docs([])
        )
            .All()["Tagging"];
}
