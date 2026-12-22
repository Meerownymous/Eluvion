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
            ["wish", "WishAsPost", "VerifiedAgainst", "InRepo"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish)).Effect(new InRepo<Post>(repo)));")
                ],
                new SourceClassDocs([])
            )["Posting"]
                .Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void ReadsACraftWithItsAnswerOtherwiseAsARingOfTheCraft() =>
        Assert.Equal(
            ["wish", "VerifiedAgainst", "WishAsFollow", "Committed"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Following(Wish wish) : UseCaseEnvelope<Follow>(wish.AsSeed().VerifiedAgainst(new SelfFollow(wish)).Craft(new WishAsFollow()).CraftOrElse(new Committed<Follow>(graph), follow => new AlreadyFollowed(follow.FollowedId)));")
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
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : UseCaseEnvelope<OneOf<Post, NoSuchTimeline, Apia.Stale>>(wish.AsSeed().Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));")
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
                    CSharpSyntaxTree.ParseText("public sealed class Comments(Wish wish) : UseCaseEnvelope<OneOf<IReadOnlyList<Comment>, NoSuchPost>>(wish.AsSeed().Craft(new WishAsComments()).Effect(new Logged(log)));")
                ],
                new SourceClassDocs([])
            )["Comments"]
                .Yields
        );

    [Fact]
    public void ReadsTheClassesTheChainMakes() =>
        Assert.Equal(
            ["WishAsPost", "BlankPost", "HeldTitle", "InRepo"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish)).Effect(new InRepo<Post>(repo)));")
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
                    CSharpSyntaxTree.ParseText("public sealed class Reading(int id) : UseCaseEnvelope<Post>(async () => await id.AsSeed().Craft(new Loaded()).Yield());")
                ],
                new SourceClassDocs([])
            )["Reading"]
                .Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void ReadsTheWishAsTheFirstRingOfAChainOnTheSeed() =>
        Assert.Equal(
            ["wish", "WishAsPost", "InRepo"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo))) { public sealed record Wish(string Text); }")
                ],
                new SourceClassDocs([])
            )["Posting"]
                .Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void BuildsTheFirstRingOfAChainOnTheSeedFromTheFieldsOfTheWish() =>
        Assert.Equal(
            ["wish Wish string Text"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo))) { public sealed record Wish(string Text); }")
                ],
                new SourceClassDocs([])
            )["Posting"]
                .Rings[0]
                .Parts
                .Select(part => $"{part.Parameter} {part.ClassName} {string.Join(", ", part.Fields)}")
        );

    [Fact]
    public void ReadsTheWishAsWhatTheFirstRingOfAChainOnTheSeedTakes() =>
        Assert.Equal(
            ["wish takes"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo))) { public sealed record Wish(string Text); }")
                ],
                new SourceClassDocs([])
            )["Posting"]
                .Rings[0]
                .Touches
                .Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public void ReadsEveryValueAUseCaseOfAWishCanYield() =>
        Assert.Equal(
            ["Post", "NoSuchTimeline", "Stale"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, OneOf<Post, NoSuchTimeline, Apia.Stale>>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));")
                ],
                new SourceClassDocs([])
            )["Posting"]
                .Yields
        );

    [Fact]
    public void NamesEveryUseCaseOfTheSources() =>
        Assert.Equal(
            ["Deletion", "Posting"],
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));"),
                    CSharpSyntaxTree.ParseText("public sealed class Deletion(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).Effect(new OutOfRepo(repo)));"),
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

    [Fact]
    public async Task ReadsTheReversibleWritesOfAFlatChainAsRingsWithTheirReversals() =>
        Assert.Equal(
            ["wish", "WishAsOrder", "VerifiedAgainst", "ReservedPieces < ReleasedPieces", "InOrders < RemovedOrder", "OrderAsPlaced"],
            (
                await new OrderPlacementChain()
                    .Yield()
            ).Rings
                .Select(ring => ring.Back.Length > 0 ? $"{ring.Name} < {ring.Back}" : ring.Name)
        );

    [Fact]
    public async Task ReadsTheReversibleSectionOfAFlatChainFromItsFirstWriteToItsLast() =>
        Assert.Equal(
            [3, 4],
            (
                await new OrderPlacementChain()
                    .Yield()
            ).Section
        );

    [Fact]
    public void LeavesASettledWithoutAReversibleOutOfTheSection() =>
        Assert.Empty(
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().VerifiedAgainst(new BlankPost(wish)).Effect(new InRepo<Post>(repo)).Settled(new PostAsPublished()));")
                ],
                new SourceClassDocs([])
            )["Posting"]
                .Section
        );

    [Fact]
    public void HoldsNoSeedThatStartsAChain() =>
        Assert.False(
            new UseCaseChains(
                [
                    CSharpSyntaxTree.ParseText("public sealed class FoundPost(IRepo repo, Guid id) : SeedEnvelope<Post>(id.AsSeed().Craft(new PostFromRepo(repo)));")
                ],
                new SourceClassDocs([])
            ).ContainsKey("FoundPost")
        );
}
