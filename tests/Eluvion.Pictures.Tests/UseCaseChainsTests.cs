using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UseCaseChainsTests
{
    [Fact]
    public async Task ReadsTheRingsOfAUseCase() =>
        Assert.Equal(
            ["FromJson", "AsPost", "InRepo", "Published"],
            (
                await new PostCreationChain()
                    .Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsTheReversalOfAnEffect() =>
        Assert.Equal(
            "OutOfRepo",
            (
                await new PostCreationChain()
                    .Yield()
            ).Rings[2]
                .Back
        );

    [Fact]
    public async Task DescribesARingByItsDocComment() =>
        Assert.Equal(
            "An effect that adds the post it is given to the given repo.",
            (
                await new PostCreationChain()
                    .Yield()
            ).Rings[2]
                .Doc?.Txt
        );

    [Fact]
    public async Task KeepsTheLinesOfARing() =>
        Assert.Equal(
            ".VerifiedAgainst(\n    new UnknownPost(branch, wish.PostId),\n    new UnlabelledTag(wish)\n)",
            (
                await new LaidTaggingChain()
                    .Yield()
            ).Rings[1]
                .Code
        );

    [Fact]
    public async Task KeepsTheLinesOfTheSeed() =>
        Assert.Equal(
            "await new Tagged(wish.PostId)\n    .AsSeed()",
            (
                await new LaidTaggingChain()
                    .Yield()
            ).Rings[0]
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
                new SourceClassDocs([])
            )["Posting"]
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
                new SourceClassDocs([])
            )["Following"]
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
                new SourceClassDocs([])
            )["Posting"]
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
                new SourceClassDocs([])
            )["Comments"]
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
                new SourceClassDocs([])
            )["Posting"]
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
                new SourceClassDocs([])
            )["Reading"]
                .Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void NamesEveryUseCaseOfTheSources() =>
        Assert.Equal(
            ["Deletion", "Posting"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : SeedEnvelope<Post>(new WishedPost(wish).Effect(new InRepo<Post>(repo)));"),
                    CSharpSyntaxTree.ParseText("public sealed class Deletion(Wish wish) : SeedEnvelope<Post>(new WishedPost(wish).Effect(new OutOfRepo(repo)));"),
                    CSharpSyntaxTree.ParseText("public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });")
                ],
                new SourceClassDocs([])
            ).Keys
                .Order()
        );

    [Fact]
    public void HoldsNoClassThatIsNoUseCase() =>
        Assert.False(
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });")
                ],
                new SourceClassDocs([])
            ).ContainsKey("InRepo")
        );
}
