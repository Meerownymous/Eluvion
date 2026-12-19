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
            Chain()
                .Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void ReadsTheReversalOfAnEffect() =>
        Assert.Equal(
            "OutOfRepo",
            Chain()
                .Rings[2]
                .Back
        );

    [Fact]
    public void DescribesARingByItsDocComment() =>
        Assert.Equal(
            "An effect that adds the post it is given to the given repo.",
            Chain()
                .Rings[2]
                .Doc?.Txt
        );

    [Fact]
    public void KeepsTheLinesOfARing() =>
        Assert.Equal(
            ".VerifiedAgainst(\n    new UnknownPost(branch, wish.PostId),\n    new UnlabelledTag(wish)\n)",
            Laid()
                .Rings[1]
                .Code
        );

    [Fact]
    public void KeepsTheLinesOfTheSeed() =>
        Assert.Equal(
            "await new Tagged(wish.PostId)\n    .AsSeed()",
            Laid()
                .Rings[0]
                .Code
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
                .All()["Posting"]
                .Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void ReadsACraftWithItsAnswerOtherwiseAsARingOfTheCraft() =>
        Assert.Equal(
            ["WishedFollow", "VerifiedAgainst", "Committed"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Following(Wish wish) : SeedEnvelope<Follow>(new WishedFollow(wish).VerifiedAgainst(new SelfFollow(wish)).CraftOrElse(new Committed<Follow>(graph), new AlreadyFollowed(wish.FollowedId)));")
                ],
                new Docs([])
            )
                .All()["Following"]
                .Rings
                .Select(ring => ring.Name)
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
                .All()["Posting"]
                .Yields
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
                .All()["Comments"]
                .Yields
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
                .All()["Posting"]
                .Uses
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
                .All()["Reading"]
                .Rings
                .Select(ring => ring.Name)
        );

    private static Chain Chain()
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
    private static Chain Laid() =>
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
