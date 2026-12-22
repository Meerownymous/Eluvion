using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ShapesDrawingTests
{
    [Fact]
    public async Task ShapesAClassByTheEnvelopeItWears() =>
        Assert.Equal(
            "IEffect",
            (string?)(
                await new PostStepShapes("new InRepo(repo, log)")
                    .Yield()
            )[0]?[1]
        );

    [Fact]
    public async Task ShapesACaseOnTheValueAsACraft() =>
        Assert.Equal(
            "ICraft",
            (string?)(
                await new PostStepShapes("new BlankPost(wish)")
                    .Yield()
            )[0]?[1]
        );

    [Fact]
    public async Task WritesTheInterfaceWithWhatItIsOf() =>
        Assert.Equal(
            "ICraft<Post, Refusal>",
            (string?)(
                await new PostStepShapes("new BlankPost(wish)")
                    .Yield()
            )[0]?[8]
        );

    [Fact]
    public async Task WritesTheClassOfWhatTheUseCaseMakesItOf() =>
        Assert.Equal(
            ["Committed<Post, NoSuchPost, Unacceptable>", "ICraft<Post, OneOf<Post, NoSuchPost, Unacceptable>>"],
            (
                await new DrawnShapes(
                    "Posting",
                    """
                    public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);
                    public sealed class Committed<T, TRefusal1, TRefusal2>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal1, TRefusal2>>(_ => default);
                    public sealed class Posting(Wish wish, IBranch branch) : UseCaseEnvelope<Post>(new Wished(wish).Craft(new Committed<Post, NoSuchPost, Unacceptable>(branch)));
                    """
                ).Yield()
            ).AsArray()
                .Take(1)
                .SelectMany(shape =>
                    Enumerable.Range(7, 2)
                        .AsMapped(at => (string?)shape?[at])
                )
        );

    [Theory]
    [InlineData("")]
    [InlineData(".Trigger(new Noticed())")]
    public async Task WritesTheSwitchOfARefusalOfTheValueOfTheSeedAndTheOutcome(string between) =>
        Assert.Equal(
            ["CraftSwitch<Tag, OneOf<Tag, Unacceptable>>", "ICraft<Tag, OneOf<Tag, Unacceptable>>"],
            await new WrittenSwitch(
                "Tagging",
                $"""
                public sealed class TagOfWish(Wish wish) : SeedEnvelope<Tag>(() => new Tag());
                public sealed class Noticed() : TriggerEnvelope(() => default);
                public sealed class UnlabelledTag(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, () => new Unacceptable());
                public sealed class Tagging(Wish wish) : UseCaseEnvelope<OneOf<Tag, Unacceptable>>(new TagOfWish(wish){between}.VerifiedAgainst(new UnlabelledTag(wish)));
                """
            ).Yield()
        );

    [Fact]
    public async Task WritesTheSwitchOfARefusalOfTheValueTheRefusalSees() =>
        Assert.Equal(
            ["CraftSwitch<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>", "ICraft<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>"],
            await new WrittenSwitch(
                "Showing",
                """
                public sealed class WishAsPost(IRecall recall) : CraftEnvelope<Wish, OneOf<Post, NotFound>>(wish => recall.Post(wish.PostId));
                public sealed class UnknownPost() : CaseEnvelope<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost());
                public sealed class Showing(IRecall recall) : UseCaseEnvelope<Wish, OneOf<Photo, NoSuchPost>>(seed => seed.Craft(new WishAsPost(recall)).VerifiedAgainst(new UnknownPost()));
                """
            ).Yield()
        );

    [Fact]
    public async Task TakesOfClassesOfOneNameTheOneBesideTheUseCase() =>
        Assert.Equal(
            "ISeed<OneOf<Like, NoSuchPost>>",
            (string?)(
                await new DrawnShapes(
                    "PostLiking",
                    new UnknownPostSources()
                ).Yield()
            )[0]?[8]
        );

    [Fact]
    public async Task DescribesOfClassesOfOneNameTheOneThatTheUseCaseMeans() =>
        Assert.Equal(
            "NoSuchPost, where no post is there to like.",
            (string?)(
                await new DrawnShapes(
                    "PostLiking",
                    new UnknownPostSources()
                ).Yield()
            )[0]?[4]
        );

    [Fact]
    public async Task TakesWhatTheConstructorTakes() =>
        Assert.Equal(
            """["Store repo","Log log"]""",
            (
                await new PostStepShapes("new InRepo(repo, log)")
                    .Yield()
            )[0]?[3]
                ?.ToJsonString()
        );

    [Fact]
    public async Task LeavesOutWhatIsNoStep() =>
        Assert.Equal(
            ["BlankPost"],
            (
                await new PostStepShapes("new Refusal()", "new BlankPost(wish)", "new Unknown()")
                    .Yield()
            ).AsArray()
                .Select(shape => (string?)shape?[0])
        );

    [Fact]
    public async Task ShapesAClassWhoseDocumentedPartNamesNoEnvelope() =>
        Assert.Equal(
            ["IEffect"],
            (
                await new DrawnShapes(
                    "Posting",
                    new PartialClassSources()
                ).Yield()
            ).AsArray()
                .AsMapped(shape => (string?)shape?[1])
        );

    [Fact]
    public async Task ShapesAClassOfAnotherNamespaceWhereTheUseCaseHasOneOfItsName() =>
        Assert.Equal(
            "IEffect<Photo>",
            (string?)(
                await new DrawnShapes(
                    "PostDeletion",
                    """
                    namespace App.Posts
                    {
                        public sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });
                        public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Photos.Gone(repo)));
                    }
                    namespace App.Photos { public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { }); }
                    """
                ).Yield()
            )[0]?[8]
        );

    [Fact]
    public async Task ShapesTheFirstClassOfAnEnvelopeWhereSeveralShareAName() =>
        Assert.Equal(
            ["IEffect<Photo>"],
            (
                await new DrawnShapes(
                    "PostDeletion",
                    """
                    namespace App.Posts
                    {
                        public sealed class Gone(Post post);
                        public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Trigger(new Gone(post)).Effect(new Photos.Gone(repo)).Effect(new Tags.Gone(repo)));
                    }
                    namespace App.Photos { public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { }); }
                    namespace App.Tags { public sealed class Gone(Store repo) : EffectEnvelope<Tag>(_ => { }); }
                    """
                ).Yield()
            ).AsArray()
                .AsMapped(shape => (string?)shape?[8])
        );

    [Fact]
    public async Task ShapesEachClassThatTheChainMakesOnceFromTheSeedOutwards() =>
        Assert.Equal(
            ["WishAsPost", "BlankPost", "HeldTitle", "InRepo", "CraftSwitch"],
            (
                await new DrawnShapes(
                    "Posting",
                    """
                    public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });
                    public sealed class HeldTitle(Wish wish) : CaseEnvelope<Post>(() => true, () => new Refusal());
                    public sealed class BlankPost(Wish wish) : CaseEnvelope<Post>(() => true, () => new Refusal());
                    public sealed class WishAsPost() : CraftEnvelope<Wish, Post>(_ => default);
                    public sealed class Posting(Wish wish, Store repo, Store archive) : UseCaseEnvelope<Post>(
                        wish.AsSeed()
                            .Craft(new WishAsPost())
                            .VerifiedAgainst(new BlankPost(wish), new HeldTitle(wish))
                            .Effect(new InRepo<Post>(repo))
                            .Effect(new InRepo<Post>(archive))
                    );
                    """
                ).Yield()
            ).AsArray()
                .AsMapped(shape => (string?)shape?[0])
        );

    [Theory]
    [InlineData("")]
    [InlineData(".Reversible(new InBucket())")]
    [InlineData(".Reversible(new InBucket()).Effect(new InRepo<Post>(repo)).Settled()")]
    [InlineData(".Trigger(new Noticed())")]
    [InlineData(".Effect(effect)")]
    [InlineData(".Effect(effect).Trigger(trigger)")]
    [InlineData(".Craft(craft)", "TIn")]
    [InlineData(".Craft(craft).Trigger(new Noticed())", "TIn")]
    [InlineData(".AtLeast(1, new Noticed(), new Noticed())")]
    [InlineData(".Switch([new HeldPost()], new WishAsPost())", "TIn")]
    [InlineData(".Branch(() => true, new WishAsPost(), new WishAsPost())", "TIn")]
    [InlineData(".Answered(post => post, stale => stale)", "TIn")]
    [InlineData(".Spread()", "TIn")]
    [InlineData(".FirstSpawned()", "TIn")]
    [InlineData(".LastSpawned()", "TIn")]
    [InlineData(".Drained()", "TIn")]
    [InlineData(".Liked()", "TIn")]
    [InlineData(".Drained().Effect(effect).Trigger(trigger)", "TIn")]
    [InlineData(".Liked().Craft(new WishAsPost())")]
    public async Task WritesTheSwitchOfTheLastValueNamedAheadOfIt(string between, string value = "Post") =>
        Assert.Equal(
            [$"CraftSwitch<{value}, OneOf<Post, Refusal>>", $"ICraft<{value}, OneOf<Post, Refusal>>"],
            await new WrittenSwitch(
                "Posting",
                $"""
                public sealed class WishAsPost() : CraftEnvelope<Wish, Post>(_ => default);
                public sealed class InBucket() : EffectEnvelope<ReversalFailure<Wish>>(_ => default);
                public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => default);
                public sealed class Noticed() : TriggerEnvelope(() => default);
                public sealed class BlankPost(Wish wish) : CaseEnvelope<OneOf<Post, Refusal>>(() => true, () => new Refusal());
                public sealed class Posting(Wish wish, Store repo, ICraft<Post, Post> craft, IEffect<Post> effect, ITrigger trigger) : UseCaseEnvelope<OneOf<Post, Refusal>>(wish.AsSeed().Craft(new WishAsPost()){between}.VerifiedAgainst(new BlankPost(wish)));
                """
            ).Yield()
        );

    [Fact]
    public async Task LeavesOutTheClassesOfEluvion() =>
        Assert.Equal(
            ["InRepo"],
            (
                await new DrawnShapes(
                    "Posting",
                    new ParsedSources(
                        [
                            """
                            using Eluvion.Effect;
                            public sealed class InRepo(Store repo) : EffectEnvelope<Post>(_ => { });
                            public sealed class Posting(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Validated<Post>(held)).Effect(new InRepo(repo)));
                            """
                        ]
                    ),
                    new ParsedSources()
                ).Yield()
            ).AsArray()
                .AsMapped(shape => (string?)shape?[0])
        );
}
