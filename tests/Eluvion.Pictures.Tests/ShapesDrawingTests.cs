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
            "ICraft<Post, IOptional<Refusal>>",
            (string?)(
                await new PostStepShapes("new BlankPost(wish)")
                    .Yield()
            )[0]?[8]
        );

    [Fact]
    public async Task WritesTheClassOfWhatTheUseCaseMakesItOf() =>
        Assert.Equal(
            ["Committed<Post, NoSuchPost, Unacceptable>", "ICraft<Post, OneOf<Post, NoSuchPost, Unacceptable>>"],
            await new WrittenShape(
                "Committed",
                new DrawnShapes(
                    "Posting",
                    """
                    public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);
                    public sealed class Committed<T, TRefusal1, TRefusal2>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal1, TRefusal2>>(_ => default);
                    public sealed class Posting(Wish wish, IBranch branch) : UseCaseEnvelope<Post>(new Wished(wish).Craft(new Committed<Post, NoSuchPost, Unacceptable>(branch)));
                    """
                )
            ).Yield()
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
                public sealed class UnlabelledTag(Wish wish) : SeedEnvelope<IOptional<OneOf<Tag, Unacceptable>>>(new ConditionalSeed<OneOf<Tag, Unacceptable>>(() => true, () => new Unacceptable()));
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
                public sealed class UnknownPost() : CraftEnvelope<OneOf<Post, NotFound>, IOptional<OneOf<Photo, NoSuchPost>>>(new ConditionalCraft<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost()));
                public sealed class Showing(IRecall recall) : UseCaseEnvelope<Wish, OneOf<Photo, NoSuchPost>>(seed => seed.Craft(new WishAsPost(recall)).VerifiedAgainst(new UnknownPost()));
                """
            ).Yield()
        );

    [Fact]
    public async Task TakesOfClassesOfOneNameTheOneBesideTheUseCase() =>
        Assert.Equal(
            "ISeed<IOptional<OneOf<Like, NoSuchPost>>>",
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
                    public sealed class HeldTitle(Wish wish) : SeedEnvelope<IOptional<Post>>(new ConditionalSeed<Post>(() => true, () => new Refusal()));
                    public sealed class BlankPost(Wish wish) : SeedEnvelope<IOptional<Post>>(new ConditionalSeed<Post>(() => true, () => new Refusal()));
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
    [InlineData(".AllAttempted(effect)")]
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
                public sealed class HeldPost() : CraftEnvelope<Post, IOptional<Post>>(new ConditionalCraft<Post, Post>(_ => true, post => post));
                public sealed class BlankPost(Wish wish) : SeedEnvelope<IOptional<OneOf<Post, Refusal>>>(new ConditionalSeed<OneOf<Post, Refusal>>(() => true, () => new Refusal()));
                public sealed class Posting(Wish wish, Store repo, ICraft<Post, Post> craft, IEffect<Post> effect, ITrigger trigger) : UseCaseEnvelope<OneOf<Post, Refusal>>(wish.AsSeed().Craft(new WishAsPost()){between}.VerifiedAgainst(new BlankPost(wish)));
                """
            ).Yield()
        );

    [Theory]
    [InlineData(".Craft(new WishAsPost())", ".Craft(new PostAsLike())", "Like")]
    [InlineData(".Craft(new WishAsPost())", ".Craft(craft)", "Like")]
    [InlineData(".Craft(new WishAsPost())", ".Craft(post => new Like(post.Title))", "Like")]
    [InlineData(".Craft(new WishAsPost())", ".Craft(post => post.Title)", "string")]
    [InlineData(".Craft(new WishAsPost())", ".Craft(post => post.Nickname)", "string?")]
    [InlineData(".Craft(new WishAsPost())", ".Switch([new LikedPost()], new PostAsLike())", "Like")]
    [InlineData(".Craft(new WishAsPost())", ".Branch(() => true, new PostAsLike(), new PostAsLike())", "Like")]
    [InlineData(".Craft(new WishAsPost())", ".Reversible(new InBucket()).Craft(new PostAsLike()).Settled()", "Like")]
    [InlineData(".Craft(new WishAsPost())", ".Liked()", "Like")]
    [InlineData(".Craft(new WishAsOutcome())", ".Answered(post => new Like(post.Title), stale => new Like(\"\"))", "Like")]
    [InlineData(".Craft(new WishAsPosts())", ".Spread().FirstSpawned()", "IOptional<Post>")]
    [InlineData(".Craft(new WishAsPosts())", ".Spread().LastSpawned()", "IOptional<Post>")]
    [InlineData(".Craft(new WishAsPosts())", ".Spread().Drained()", "IEnumerable<Post>")]
    [InlineData(".Craft(new WishAsPosts()).Spread().Craft(new PostAsLike())", ".FirstSpawned()", "IOptional<Like>")]
    [InlineData(".Craft(new WishAsPosts()).Spread().Craft(new PostAsLike())", ".LastSpawned()", "IOptional<Like>")]
    [InlineData(".Craft(new WishAsPosts()).Spread().Craft(new PostAsLike())", ".Drained()", "IEnumerable<Like>")]
    [InlineData(".Craft(new WishAsPosts()).Spread().Craft(new PostAsLike())", ".Matching(like => true).Drained()", "IEnumerable<Like>")]
    [InlineData(".Craft(new WishAsPosts())", ".Spread().FirstSpawned().Craft(new FoundAsOutcome())", "OneOf<Post, Stale>")]
    [InlineData(".Craft(new WishAsPosts())", ".Spread().Drained().Spread().LastSpawned()", "IOptional<Post>")]
    [InlineData(".Craft(new WishAsPost())", ".Switch([new LikedPost()], new PostAsLike()).Branch(() => true, new LikeAsPost(), new LikeAsPost())", "Post")]
    [InlineData(".Craft(new WishAsPost())", ".Liked().Craft(new LikeAsPost()).Craft(new PostAsPosts()).Spread().FirstSpawned()", "IOptional<Post>")]
    public async Task WritesTheSwitchOfTheValueThatACallChangesTo(string ahead, string changing, string value) =>
        Assert.Equal(
            Enumerable.Repeat(new[] { $"CraftSwitch<{value}, Stale>", $"ICraft<{value}, Stale>" }, 3)
                .SelectMany(written => written),
            await new CraftSwitchesBehindChange(ahead, changing, new EluvionCompilation())
                .Yield()
        );

    [Theory]
    [InlineData("", "Posting.Wish")]
    [InlineData(".Effect(_ => { })", "Posting.Wish")]
    [InlineData(".Trigger(trigger)", "Posting.Wish")]
    [InlineData(".Craft(new WishAsPost()).Effect(effect).Trigger(trigger)", "Post")]
    [InlineData(".Craft(new WishAsPost()).Branch(() => true, new InRepo(), new InRepo())", "Post")]
    [InlineData(".Craft(new WishAsPost()).Branch(() => true, new Noticed(), new Noticed())", "Post")]
    [InlineData(".Craft(new WishAsPosts()).AtLeast(1, new InArchive(), new InArchive())", "IEnumerable<Post>")]
    [InlineData(".Craft(new WishAsPosts()).AllAttempted(new InRepo())", "IEnumerable<Post>")]
    public async Task WritesTheSwitchOfTheValueThatTravelsOn(string ahead, string value) =>
        Assert.Equal(
            [$"CraftSwitch<{value}, Stale>", $"ICraft<{value}, Stale>"],
            await new CraftSwitchBehind(ahead, new EluvionCompilation())
                .Yield()
        );

    [Theory]
    [InlineData(".Craft(new FromPackage())")]
    [InlineData(".Craft(new FromPackage()).Trigger(trigger)")]
    [InlineData(".Craft(new WishAsPost()).Craft(new FromPackage<Post, Like>())")]
    [InlineData(".Craft(new WishAsPost()).Craft(post => post.FromPackage)")]
    [InlineData(".Craft(new WishAsPost()).FromPackage()")]
    [InlineData(".Craft(new WishAsPost()).FromPackage().Trigger(trigger)")]
    [InlineData(".Craft(new WishAsPackage()).Craft(package => package.Title)")]
    [InlineData(".Craft(new WishAsPost()).Switch(new FromPackage(), new FromPackage())")]
    public async Task LeavesTheValueOpenWhereItComesFromAPackageOutOfReach(string ahead) =>
        Assert.Equal(
            ["CraftSwitch<TIn, Stale>", "ICraft<TIn, Stale>"],
            await new CraftSwitchBehind(ahead, new EluvionCompilation())
                .Yield()
        );

    [Theory]
    [InlineData(".Craft(new FromPackage()).Craft(new PostAsLike())", "Like")]
    [InlineData(".FromPackage().Craft(new PostAsLike())", "Like")]
    [InlineData(".FromPackage().Craft(new LikedPost())", "IOptional<Like>")]
    [InlineData(".Craft(new WishAsPost()).Effect(new FromPackage())", "Post")]
    [InlineData(".Craft(new WishAsPackage())", "Package")]
    [InlineData(".Craft(new WishAsPackages()).Spread().FirstSpawned()", "IOptional<Package>")]
    public async Task WritesTheSwitchOfAValueKnownBesideAPackageOutOfReach(string ahead, string value) =>
        Assert.Equal(
            [$"CraftSwitch<{value}, Stale>", $"ICraft<{value}, Stale>"],
            await new CraftSwitchBehind(ahead, new EluvionCompilation())
                .Yield()
        );

    [Theory]
    [InlineData("new Unwanted<Stale>(new Stale())")]
    [InlineData("new Removed()")]
    [InlineData("new Withdrawn()")]
    [InlineData("refusal")]
    [InlineData("new ConditionalCraft<Post, Stale>(_ => true, _ => new Stale())")]
    [InlineData("refusal, new Unwanted<Stale>(new Stale())")]
    public async Task WritesTheSwitchOfTheOutcomeThatItsRefusalsAnswerWith(string refusals) =>
        Assert.Equal(
            ["CraftSwitch<Post, Stale>", "ICraft<Post, Stale>"],
            await new CraftSwitchBehind(".Craft(new WishAsPost())", refusals, new EluvionCompilation())
                .Yield()
        );

    [Theory]
    [InlineData("new Unwanted<Stale>(new Stale())", "Stale")]
    [InlineData("new Withdrawn()", "Stale")]
    [InlineData("new ConditionalCraft<Post, Stale>(_ => true, _ => new Stale())", "Stale")]
    [InlineData("new FromPackage(), new Refused()", "Stale")]
    [InlineData("new FromPackage()", "TOut")]
    [InlineData("new FromPackage(new LikedPost())", "TOut")]
    [InlineData("new Removed()", "TOut")]
    [InlineData("refusal", "TOut")]
    public async Task WritesTheOutcomeBehindAPackageOutOfReachWhereARefusalNamesIt(string refusals, string outcome) =>
        Assert.Equal(
            [$"CraftSwitch<Post, {outcome}>", $"ICraft<Post, {outcome}>"],
            await new CraftSwitchBehind(".FromPackage().Craft(new WishAsPost())", refusals, new EluvionCompilation())
                .Yield()
        );

    [Theory]
    [InlineData(".Craft(new WishAsPots())", "new Refused()")]
    [InlineData(".Craft(new WishAsPost())", "new Refusd()")]
    [InlineData(".Craft(new FromPackage()).Trigger(triger)", "new Refused()")]
    public async Task RejectsACaseWithATypo(string ahead, string refusals) => await
        Assert.ThrowsAsync<InvalidOperationException>(() =>
            new CraftSwitchBehind(ahead, refusals, new EluvionCompilation())
                .Yield()
        );

    [Fact]
    public async Task WritesTheSwitchOfTheValueThatAUseCaseOfAnyValueIsOf() =>
        Assert.Equal(
            ["CraftSwitch<T, Refusal>", "ICraft<T, Refusal>"],
            await new WrittenSwitch(
                "Keeping",
                new ParsedSources(
                    [
                        """
                        using Eluvion.Craft;
                        using Eluvion.Seed;
                        using Eluvion.UseCase;
                        using Tonga;
                        public sealed record Refusal();
                        public sealed class Unwanted() : SeedEnvelope<IOptional<Refusal>>(new ConditionalSeed<Refusal>(() => true, new Refusal()));
                        public sealed class Keeping<T>() : UseCaseEnvelope<T, Refusal>(seed => seed.VerifiedAgainst(new Unwanted()).Settled(new AsCraft<T, Refusal>(_ => new Refusal())));
                        """
                    ]
                ),
                new EluvionCompilation()
            ).Yield()
        );

    [Fact]
    public async Task WritesTheSwitchOfTheValueOfASeedThatTheUseCaseMakes() =>
        Assert.Equal(
            ["CraftSwitch<int, Refusal>", "ICraft<int, Refusal>"],
            await new WrittenSwitch(
                "Counting",
                new ParsedSources(
                    [
                        """
                        using Eluvion.Craft;
                        using Eluvion.Seed;
                        using Eluvion.UseCase;
                        using Tonga;
                        public sealed record Refusal();
                        public sealed class Unwanted() : SeedEnvelope<IOptional<Refusal>>(new ConditionalSeed<Refusal>(() => true, new Refusal()));
                        public sealed class Counting() : UseCaseEnvelope<string, Refusal>(_ => new AsSeed<int>(1).VerifiedAgainst(new Unwanted()).Settled(new AsCraft<int, Refusal>(_ => new Refusal())));
                        """
                    ]
                ),
                new EluvionCompilation()
            ).Yield()
        );

    [Fact]
    public async Task WritesTheSwitchOfTheValueWhereARefusalSeesAny() =>
        Assert.Equal(
            ["CraftSwitch<Post, Refusal>", "ICraft<Post, Refusal>"],
            await new WrittenSwitch(
                "Posting",
                """
                public sealed class WishAsPost() : CraftEnvelope<Wish, Post>(_ => default);
                public sealed class Unwanted<T>() : CraftEnvelope<T, IOptional<Refusal>>(new ConditionalCraft<T, Refusal>(_ => true, _ => new Refusal()));
                public sealed class Posting() : UseCaseEnvelope<Wish, Refusal>(seed => seed.Craft(new WishAsPost()).VerifiedAgainst(new Unwanted<Post>()));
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
                            using Eluvion;
                            using Eluvion.Effect;
                            using Eluvion.UseCase;
                            public sealed record Post(string Title);
                            public sealed record Store(string Folder);
                            public sealed class InRepo(Store repo) : EffectEnvelope<Post>(_ => { });
                            public sealed class Posting(IFact<Post> held, Store repo) : UseCaseEnvelope<Post, Post>(seed => seed.Effect(new Validated<Post>(held)).Effect(new InRepo(repo)));
                            """
                        ]
                    ),
                    new EluvionCompilation()
                ).Yield()
            ).AsArray()
                .AsMapped(shape => (string?)shape?[0])
        );
}
