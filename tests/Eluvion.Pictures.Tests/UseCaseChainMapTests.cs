using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UseCaseChainMapTests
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
    public async Task ReadsTheRefusalsAsOneRing() =>
        Assert.Equal(
            ["wish", "WishAsPost", "VerifiedAgainst", "InRepo"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish)).Effect(new InRepo<Post>(repo)));"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsACraftWithItsAnswerOtherwiseAsARingOfTheCraft() =>
        Assert.Equal(
            ["wish", "VerifiedAgainst", "WishAsFollow", "Committed"],
            (
                await new ReadChain(
                    "Following",
                    "public sealed class Following(Wish wish) : UseCaseEnvelope<Follow>(wish.AsSeed().VerifiedAgainst(new SelfFollow(wish)).Craft(new WishAsFollow()).CraftOrElse(new Committed<Follow>(graph), follow => new AlreadyFollowed(follow.FollowedId)));"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsEveryValueTheUseCaseCanYield() =>
        Assert.Equal(
            ["Post", "NoSuchTimeline", "Stale"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Wish wish) : UseCaseEnvelope<OneOf<Post, NoSuchTimeline, Apia.Stale>>(wish.AsSeed().Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));"
                ).Yield()
            ).Yields
        );

    [Fact]
    public async Task WritesAListTheUseCaseCanYieldAsWhatItHolds() =>
        Assert.Equal(
            ["Comment[]", "NoSuchPost"],
            (
                await new ReadChain(
                    "Comments",
                    "public sealed class Comments(Wish wish) : UseCaseEnvelope<OneOf<IReadOnlyList<Comment>, NoSuchPost>>(wish.AsSeed().Craft(new WishAsComments()).Effect(new Logged(log)));"
                ).Yield()
            ).Yields
        );

    [Fact]
    public async Task ReadsTheClassesTheChainMakes() =>
        Assert.Equal(
            ["WishAsPost", "BlankPost", "HeldTitle", "InRepo"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish)).Effect(new InRepo<Post>(repo)));"
                ).Yield()
            ).Uses
        );

    [Fact]
    public async Task ReadsAUseCaseThatAwaitsItsChain() =>
        Assert.Equal(
            ["id", "Loaded"],
            (
                await new ReadChain(
                    "Reading",
                    "public sealed class Reading(int id) : UseCaseEnvelope<Post>(async () => await id.AsSeed().Craft(new Loaded()).Yield());"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsTheWishAsTheFirstRingOfAChainOnTheSeed() =>
        Assert.Equal(
            ["wish", "WishAsPost", "InRepo"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo))) { public sealed record Wish(string Text); }"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task BuildsTheFirstRingOfAChainOnTheSeedFromTheFieldsOfTheWish() =>
        Assert.Equal(
            ["wish Wish string Text"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo))) { public sealed record Wish(string Text); }"
                ).Yield()
            ).Rings[0]
                .Parts
                .Select(part => $"{part.Parameter} {part.ClassName} {string.Join(", ", part.Fields)}")
        );

    [Fact]
    public async Task ReadsTheWishAsWhatTheFirstRingOfAChainOnTheSeedTakes() =>
        Assert.Equal(
            ["wish takes"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, Post>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo))) { public sealed record Wish(string Text); }"
                ).Yield()
            ).Rings[0]
                .Touches
                .Select(touch => $"{touch.Parameter} {touch.How}")
        );

    [Fact]
    public async Task ReadsEveryValueAUseCaseOfAWishCanYield() =>
        Assert.Equal(
            ["Post", "NoSuchTimeline", "Stale"],
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Store repo) : UseCaseEnvelope<Posting.Wish, OneOf<Post, NoSuchTimeline, Apia.Stale>>(seed => seed.Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));"
                ).Yield()
            ).Yields
        );

    [Fact]
    public async Task ReadsAUseCaseBesideOneItCannotRead() =>
        Assert.Equal(
            ["wish", "WishAsPost"],
            (
                await new ReadChain(
                    "Posting",
                    """
                    public sealed class Unfinished(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft());
                    public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()));
                    """
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsTheFirstUseCaseWhereSeveralShareAName() =>
        Assert.Equal(
            ["wish", "WishAsPost"],
            (
                await new ReadChain(
                    "Posting",
                    """
                    namespace Timelines { public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost())); }
                    namespace Photos { public sealed class Posting(Wish wish) : UseCaseEnvelope<Photo>(wish.AsSeed().Craft(new WishAsPhoto())); }
                    """
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void NamesEveryUseCaseOfTheSources() =>
        Assert.Equal(
            ["Deletion", "Posting"],
            new UseCaseChainMap(
                [
                    CSharpSyntaxTree.ParseText("public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));"),
                    CSharpSyntaxTree.ParseText("public sealed class Deletion(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).Effect(new OutOfRepo(repo)));"),
                    CSharpSyntaxTree.ParseText("public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });")
                ],
                new ClassDocMap([])
            ).Keys()
                .Order()
        );

    [Fact]
    public void HoldsNoClassThatIsNoUseCase() =>
        Assert.False(
            new UseCaseChainMap(
                [
                    CSharpSyntaxTree.ParseText("public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });")
                ],
                new ClassDocMap([])
            ).Keys()
                .Contains("InRepo")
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
    public async Task LeavesASettledWithoutAReversibleOutOfTheSection() =>
        Assert.Empty(
            (
                await new ReadChain(
                    "Posting",
                    "public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().VerifiedAgainst(new BlankPost(wish)).Effect(new InRepo<Post>(repo)).Settled(new PostAsPublished()));"
                ).Yield()
            ).Section
        );

    [Fact]
    public void HoldsNoSeedThatStartsAChain() =>
        Assert.False(
            new UseCaseChainMap(
                [
                    CSharpSyntaxTree.ParseText("public sealed class FoundPost(IRepo repo, Guid id) : SeedEnvelope<Post>(id.AsSeed().Craft(new PostFromRepo(repo)));")
                ],
                new ClassDocMap([])
            ).Keys()
                .Contains("FoundPost")
        );
}
