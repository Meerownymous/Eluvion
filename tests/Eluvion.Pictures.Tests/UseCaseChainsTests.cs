using Eluvion.Pictures.Tool;
using Tonga.IO;
using Tonga.Text;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UseCaseChainsTests
{
    [Fact]
    public async Task ReadsTheRingsOfAUseCase() =>
        Assert.Equal(
            ["FromJson", "AsPost", "InRepo", "Published"],
            (
                await new PostCreationChain().Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsTheReversalOfAnEffect() =>
        Assert.Equal(
            "OutOfRepo",
            (
                await new PostCreationChain().Yield()
            ).Rings[2]
                .Back
        );

    [Fact]
    public async Task DescribesARingByItsDocComment() =>
        Assert.Equal(
            "An effect that adds the post it is given to the given repo.",
            (
                await new PostCreationChain().Yield()
            ).Rings[2]
                .Doc?.Txt
        );

    [Fact]
    public async Task DescribesARingByTheClassThatTheUseCaseMeans() =>
        Assert.Equal(
            "The post gone.",
            (
                await new PostDeletionChain("/// <summary>The post gone.</summary>")
                    .Yield()
            ).Rings[1]
                .Doc
                .Txt
        );

    [Fact]
    public async Task LeavesARingWithoutADocWhereTheClassItMeansHasNone() =>
        Assert.Equal(
            new Doc(),
            (
                await new PostDeletionChain("")
                    .Yield()
            ).Rings[1]
                .Doc
        );

    [Fact]
    public async Task DescribesARingByTheClassOfAsManyArguments() =>
        Assert.Equal(
            "Committed<T, TRefusal>(IBranch branch)",
            (
                await new ReadChain(
                    "Tagging",
                    """
                    /// <summary>The value once committed.</summary>
                    public sealed class Committed<T>(IBranch branch) : CraftEnvelope<T, T>(_ => default);
                    /// <summary>The value once committed.</summary>
                    public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);
                    public sealed class Tagging(Tag tag, IBranch branch) : UseCaseEnvelope<Tag>(tag.AsSeed().Craft(new Committed<Tag, NoSuchPost>(branch)));
                    """
                ).Yield()
            ).Rings[1]
                .Doc
                .Sig
        );

    [Fact]
    public async Task KeepsTheLinesOfARing() =>
        Assert.Equal(
            ".VerifiedAgainst(\n    new UnknownPost(branch, wish.PostId),\n    new UnlabelledTag(wish)\n)",
            (
                await new LaidTaggingChain().Yield()
            ).Rings[1]
                .Code
        );

    [Fact]
    public async Task KeepsTheLinesOfTheSeed() =>
        Assert.Equal(
            "await new Tagged(wish.PostId)\n    .AsSeed()",
            (
                await new LaidTaggingChain().Yield()
            ).Rings[0]
                .Code
        );

    [Fact]
    public async Task ReadsTheRefusalsAsOneRing() =>
        Assert.Equal(
            ["wish", "WishAsPost", "VerifiedAgainst", "InRepo"],
            (
                await new ChainWithConditions().Yield()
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
                    "public sealed class Following(Wish wish) : UseCaseEnvelope<Follow>(wish.AsSeed().VerifiedAgainst(new SelfFollow(wish)).Craft(new WishAsFollow()).CraftOrElse(new Committed<Follow>(graph), (follow, _) => new AlreadyFollowed(follow.FollowedId)));"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsAStepThatMeetsItsFailureAsARingOfTheStep() =>
        Assert.Equal(
            ["wish", "FoundPost", "InRepo", "LikeCount"],
            (
                await new ReadChain(
                    "Counting",
                    "public sealed class Counting(Wish wish) : UseCaseEnvelope<int>(wish.AsSeed().CraftOrRetry(new FoundPost(repo), attempts: 3).EffectOrRetry(new InRepo<Post>(repo), attempts: 3).CraftOrFallback(new LikeCount(repo), () => 0));"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsAnEffectOnEveryValueAsARingOfItsCall() =>
        Assert.Equal(
            ["wish", "WishAsPosts", "AllAttempted"],
            (
                await new ReadChain(
                    "Archiving",
                    "public sealed class Archiving(Wish wish) : UseCaseEnvelope<IEnumerable<Post>>(wish.AsSeed().Craft(new WishAsPosts()).AllAttempted(new InArchive(archive)));"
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
                await new ChainFromWish().Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task BuildsTheFirstRingOfAChainOnTheSeedFromTheFieldsOfTheWish() =>
        Assert.Equal(
            ["wish Wish string Text"],
            (
                await new ChainFromWish().Yield()
            ).Rings[0]
                .Parts
                .Select(part => $"{part.Parameter} {part.ClassName} {new Joined(", ", part.Fields).Str()}")
        );

    [Fact]
    public async Task ReadsTheWishAsWhatTheFirstRingOfAChainOnTheSeedTakes() =>
        Assert.Equal(
            ["wish takes"],
            (
                await new ChainFromWish().Yield()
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
            new UseCaseChains(
                new SourceCompilation(
                    "App",
                    new ParsedSources(
                        [
                            "public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).Effect(new InRepo<Post>(repo)));",
                            "public sealed class Deletion(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()).Effect(new OutOfRepo(repo)));",
                            "public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });"
                        ]
                    )
                ).Value()
            ).Keys()
                .Order()
        );

    [Fact]
    public void HoldsNoClassThatIsNoUseCase() =>
        Assert.False(
            new UseCaseChains(
                new SourceCompilation(
                    "App",
                    new ParsedSources(
                        [
                            "public sealed class InRepo<T>(Store repo) : EffectEnvelope<T>(_ => { });"
                        ]
                    )
                ).Value()
            ).Keys()
                .Contains("InRepo")
        );

    [Fact]
    public async Task ReadsTheReversibleWritesOfAFlatChainAsRingsWithTheirReversals() =>
        Assert.Equal(
            ["wish", "WishAsOrder", "VerifiedAgainst", "ReservedPieces < ReleasedPieces", "InOrders < RemovedOrder", "OrderAsPlaced"],
            (
                await new OrderPlacementChain().Yield()
            ).Rings
                .Select(ring => ring.Back.Length > 0 ? $"{ring.Name} < {ring.Back}" : ring.Name)
        );

    [Fact]
    public async Task ReadsTheReversibleSectionOfAFlatChainFromItsFirstWriteToItsLast() =>
        Assert.Equal(
            [3, 4],
            (
                await new OrderPlacementChain().Yield()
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
            new UseCaseChains(
                new SourceCompilation(
                    "App",
                    new ParsedSources(
                        [
                            "public sealed class FoundPost(IRepo repo, Guid id) : SeedEnvelope<Post>(id.AsSeed().Craft(new PostFromRepo(repo)));"
                        ]
                    )
                ).Value()
            ).Keys()
                .Contains("FoundPost")
        );

    [Fact]
    public async Task LeavesARingWithoutADocWhereItsStepIsNotMadeInPlace() =>
        Assert.Equal(
            new Doc(),
            (
                await new ReadChain(
                    "Tagging",
                    """
                    /// <summary>The value once committed.</summary>
                    public sealed class Committed(IBranch branch) : CraftEnvelope<Tag, Tag>(_ => default);
                    public sealed class Tagging(Tag tag, Steps steps, IBranch branch) : UseCaseEnvelope<Tag>(tag.AsSeed().Craft(steps.Committed(branch)));
                    """
                ).Yield()
            ).Rings[1]
                .Doc
        );

    [Fact]
    public async Task NamesTheNamespaceOfTheUseCase() =>
        Assert.Equal(
            "App.Posts",
            (
                await new ReadChain(
                    "Posting",
                    "namespace App.Posts; public sealed class Posting(Wish wish) : UseCaseEnvelope<Post>(wish.AsSeed().Craft(new WishAsPost()));"
                ).Yield()
            ).Namespace
        );

    [Fact]
    public async Task DescribesARingByTheClassOfTheNamespaceBesideANestedOne() =>
        Assert.Equal(
            "The post once committed.",
            (
                await new ReadChain(
                    "Posting",
                    """
                    namespace App.Posts;
                    public sealed class Drafts
                    {
                        public sealed class Committed(IBranch branch) : CraftEnvelope<Post, Post>(_ => default);
                    }
                    /// <summary>The post once committed.</summary>
                    public sealed class Committed(IBranch branch) : CraftEnvelope<Post, Post>(_ => default);
                    public sealed class Posting(Post post, IBranch branch) : UseCaseEnvelope<Post>(post.AsSeed().Craft(new Committed(branch)));
                    """
                ).Yield()
            ).Rings[1]
                .Doc
                .Txt
        );

    [Fact]
    public async Task DescribesARingByTheClassThatAQualifiedNameMeans() =>
        Assert.Equal(
            "The photo gone.",
            (
                await new ReadChain(
                    "PostDeletion",
                    """
                    namespace App.Posts
                    {
                        /// <summary>The post gone.</summary>
                        public sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });
                        public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Photos.Gone(repo)));
                    }
                    namespace App.Photos
                    {
                        /// <summary>The photo gone.</summary>
                        public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { });
                    }
                    """
                ).Yield()
            ).Rings[1]
                .Doc
                .Txt
        );

    [Fact]
    public async Task DescribesARingByTheClassOfANamespaceAroundTheUseCase() =>
        Assert.Equal(
            "The post gone.",
            (
                await new ReadChain(
                    "PostDeletion",
                    """
                    namespace App
                    {
                        namespace Posts
                        {
                            namespace Tags
                            {
                                /// <summary>The tag gone.</summary>
                                public sealed class Gone(Store repo) : EffectEnvelope<Tag>(_ => { });
                            }
                            /// <summary>The post gone.</summary>
                            public sealed class Gone(Store repo) : EffectEnvelope<Post>(_ => { });
                            namespace Deletion
                            {
                                public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));
                            }
                        }
                    }
                    """
                ).Yield()
            ).Rings[1]
                .Doc
                .Txt
        );

    [Fact]
    public async Task LeavesARingWithoutADocWhereTheUseCaseSeesNoClassOfItsName() =>
        Assert.Equal(
            new Doc(),
            (
                await new ReadChain(
                    "PostDeletion",
                    """
                    namespace App.Photos
                    {
                        /// <summary>The photo gone.</summary>
                        public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { });
                    }
                    namespace App.Posts
                    {
                        public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));
                    }
                    """
                ).Yield()
            ).Rings[1]
                .Doc
        );

    [Fact]
    public async Task DescribesARingByTheClassOfAGlobalUsing() =>
        Assert.Equal(
            "The photo gone.",
            (
                await new ReadChain(
                    "PostDeletion",
                    new ParsedSources(
                        [
                            "global using Media.Photos;",
                            """
                            namespace App.Posts.Drafts;
                            /// <summary>The draft gone.</summary>
                            public sealed class Gone(Store repo) : EffectEnvelope<Draft>(_ => { });
                            """,
                            """
                            namespace Media.Photos;
                            /// <summary>The photo gone.</summary>
                            public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { });
                            """,
                            """
                            namespace App.Posts;
                            public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));
                            """
                        ]
                    )
                ).Yield()
            ).Rings[1]
                .Doc
                .Txt
        );

    [Fact]
    public async Task DescribesARingByTheDocumentedPartOfItsClass() =>
        Assert.Equal(
            new Doc("InRepo(Store repo)", "The post kept in the repo."),
            (
                await new ReadChain(
                    "Posting",
                    new PartialClassSources()
                ).Yield()
            ).Rings[1]
                .Doc
        );

    [Theory]
    [InlineData("App.csproj")]
    [InlineData("Directory.Build.props")]
    public async Task DescribesARingByTheClassOfAUsingOfTheProject(string file)
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, file),
            """<Project><ItemGroup><Using Include="Media.Photos" /></ItemGroup></Project>"""
        );
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "Gone.cs"),
            """
            namespace Media.Photos;
            /// <summary>The photo gone.</summary>
            public sealed class Gone(Store repo) : EffectEnvelope<Photo>(_ => { });
            """
        );
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "PostDeletion.cs"),
            """
            namespace App.Posts;
            public sealed class PostDeletion(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new Gone(repo)));
            """
        );
        Assert.Equal(
            "The photo gone.",
            (
                await new ReadChain(
                    "PostDeletion",
                    new ParsedSources(folder.Value().FullName)
                ).Yield()
            ).Rings[1]
                .Doc
                .Txt
        );
    }

    [Fact]
    public async Task ReadsTheRingsOfAUseCaseThatOpensItsBranch() =>
        Assert.Equal(
            ["wish", "WishAsTag", "InBranch"],
            (
                await new BranchOpeningChain().Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public async Task ReadsWhatAStepDoesWithTheBranchThatItsUseCaseOpens() =>
        Assert.Equal(
            ["branch stages True"],
            (
                await new BranchOpeningChain().Yield()
            ).Rings[2]
                .Touches
                .Select(touch => $"{touch.Parameter} {touch.How} {touch.Memory}")
        );

    [Fact]
    public async Task ReadsWhatAStepDoesWithTheRecallThatItsUseCaseOpens() =>
        Assert.Equal(
            ["recall reads True"],
            (
                await new ReadChain(
                    "Titling",
                    """
                    public sealed class Titled(IRecall recall) : CraftEnvelope<Wish, string>(wish => recall.Entities<Post>());
                    public sealed class Titling(IMemory memory) : UseCaseEnvelope<Wish, string>(seed =>
                    {
                        var recall = memory.Recall();
                        return seed.Craft(new Titled(recall));
                    });
                    """
                ).Yield()
            ).Rings[1]
                .Touches
                .Select(touch => $"{touch.Parameter} {touch.How} {touch.Memory}")
        );

    [Theory]
    [InlineData("var tag = seed.Craft(new WishAsTag()); return tag.Effect(new Logged());")]
    [InlineData("if (loud) return seed.Craft(new Loud()); return seed.Craft(new Quiet());")]
    [InlineData("if (loud) { return seed.Craft(new Loud()); } else throw new LoudException();")]
    [InlineData("var step = new WishAsTag(); return seed.Craft(step);")]
    public void LeavesOutABlockThatHidesAPartOfItsChain(string block) =>
        Assert.Empty(
            new UseCaseChains(
                new SourceCompilation(
                    "App",
                    new ParsedSources([$"public sealed class Tagging(bool loud) : UseCaseEnvelope<Wish, Tag>(seed => {{ {block} }});"])
                ).Value()
            ).Pairs()
        );

    [Theory]
    [InlineData("wish => wish.RetryingWhen(_ => true, attempts: 2, seed => seed.Craft(new WishAsTag()).Effect(new Logged()))")]
    [InlineData("wish => wish.Craft(new WishAsTag()).RetryingWhen(_ => true, attempts: 2, seed => seed.Effect(new Logged()))")]
    [InlineData("wish => wish.RetryingWhen(_ => true, attempts: 2, seed => seed.Craft(new WishAsTag())).Effect(new Logged())")]
    [InlineData("wish => wish.RetryingWhen(_ => true, attempts: 2, seed => { var tags = tagging(); return seed.Craft(new WishAsTag(tags)).Effect(new Logged()); })")]
    [InlineData("wish => { var tags = tagging(); return wish.RetryingWhen(_ => true, attempts: 2, seed => { var log = tags.Log(); return seed.Craft(new WishAsTag(tags)).Effect(new Logged(log)); }); }")]
    public async Task ReadsTheStepsThatARetryRepeats(string wishAsChain) =>
        Assert.Equal(
            ["wish", "WishAsTag", "Logged"],
            (
                await new ReadChain(
                    "Tagging",
                    $"public sealed class Tagging(Func<ITags> tagging) : UseCaseEnvelope<Wish, Tag>({wishAsChain});"
                ).Yield()
            ).Rings
                .Select(ring => ring.Name)
        );

    [Fact]
    public void LeavesOutAUseCaseWhoseRetryHidesAPartOfItsChain() =>
        Assert.Empty(
            new UseCaseChains(
                new SourceCompilation(
                    "App",
                    new ParsedSources([
                        "public sealed class Tagging() : UseCaseEnvelope<Wish, Tag>(wish => wish.RetryingWhen(_ => true, attempts: 2, seed => { var step = new WishAsTag(); return seed.Craft(step); }));"
                    ])
                ).Value()
            ).Pairs()
        );
}
