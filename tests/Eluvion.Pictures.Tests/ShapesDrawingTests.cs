using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class ShapesDrawingTests
{
    [Fact]
    public async Task ShapesAClassByTheEnvelopeItWears() =>
        Assert.Equal(
            "IEffect",
            (string?)(
                await new PostStepShapes("InRepo")
                    .Yield()
            )[0]?[1]
        );

    [Fact]
    public async Task ShapesACaseOnTheValueAsACraft() =>
        Assert.Equal(
            "ICraft",
            (string?)(
                await new PostStepShapes("BlankPost")
                    .Yield()
            )[0]?[1]
        );

    [Fact]
    public async Task WritesTheInterfaceWithWhatItIsOf() =>
        Assert.Equal(
            "ICraft<Post, Refusal>",
            (string?)(
                await new PostStepShapes("BlankPost")
                    .Yield()
            )[0]?[8]
        );

    [Fact]
    public void WritesTheClassWithItsParameters() =>
        Assert.Equal(
            "Committed<T, TRefusal>",
            (string?)new ShapesDrawing(
                new SourceDeclarations(
                    new ParsedSources(["public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);"])
                ),
                new ClassDocs([]),
                ["Committed"]
            ).Json()[0]?[7]
        );

    [Fact]
    public void WritesTheClassOfWhatTheUseCaseMakesItOf() =>
        Assert.Equal(
            ["Committed<Post, NoSuchPost, Unacceptable>", "ICraft<Post, OneOf<Post, NoSuchPost, Unacceptable>>"],
            new ShapesDrawing(
                new SourceDeclarations(
                    new ParsedSources(
                        [
                            """
                            public sealed class Committed<T, TRefusal>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal>>(_ => default);
                            public sealed class Committed<T, TRefusal1, TRefusal2>(IBranch branch) : CraftEnvelope<T, OneOf<T, TRefusal1, TRefusal2>>(_ => default);
                            """
                        ]
                    )
                ),
                new ClassDocs([]),
                ["Committed"],
                ["await new Wished(wish)", ".Craft(new Committed<Post, NoSuchPost, Unacceptable>(branch))"]
            ).Json()
                .AsArray()
                .Take(1)
                .SelectMany(shape =>
                    Enumerable.Range(7, 2)
                        .Select(at => (string?)shape?[at])
                )
        );

    [Fact]
    public async Task WritesTheSwitchOfARefusalOfTheValueOfTheSeedAndTheOutcome() =>
        Assert.Equal(
            ["CraftSwitch<Tag, OneOf<Tag, Unacceptable>>", "ICraft<Tag, OneOf<Tag, Unacceptable>>"],
            await new WrittenSwitch(
                """
                public sealed class TagOfWish(Wish wish) : SeedEnvelope<Tag>(() => new Tag());
                public sealed class UnlabelledTag(Wish wish) : CaseEnvelope<OneOf<Tag, Unacceptable>>(() => true, () => new Unacceptable());
                """,
                ["await new TagOfWish(wish)", ".VerifiedAgainst(new UnlabelledTag(wish))"]
            ).Yield()
        );

    [Fact]
    public async Task WritesTheSwitchOfARefusalOfTheValueTheRefusalSees() =>
        Assert.Equal(
            ["CraftSwitch<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>", "ICraft<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>"],
            await new WrittenSwitch(
                """
                public sealed class WishAsPost(IRecall recall) : CraftEnvelope<Wish, OneOf<Post, NotFound>>(wish => recall.Post(wish.PostId));
                public sealed class UnknownPost() : CaseEnvelope<OneOf<Post, NotFound>, OneOf<Photo, NoSuchPost>>(new Missing<Post>(), _ => new NoSuchPost());
                """,
                ["seed", ".Craft(new WishAsPost(recall))", ".VerifiedAgainst(new UnknownPost())"]
            ).Yield()
        );

    [Fact]
    public void TakesOfClassesOfOneNameTheOneBesideTheUseCase() =>
        Assert.Equal(
            "ISeed<OneOf<Like, NoSuchPost>>",
            (string?)new ShapesDrawing(
                new NearestDeclarations(
                    new SourceDeclarations(new LikingSources()),
                    "Discussion.Liking"
                ),
                new ClassDocs([]),
                ["UnknownPost"]
            ).Json()[0]?[8]
        );

    [Fact]
    public void DescribesOfClassesOfOneNameTheOneNearestTheUseCase() =>
        Assert.Equal(
            "NoSuchPost, where no post is there to like.",
            (string?)new ShapesDrawing(
                new NearestDeclarations(
                    new SourceDeclarations(new LikingSources()),
                    "Discussion.Liking"
                ),
                new ClassDocs([]),
                ["UnknownPost"]
            ).Json()[0]?[4]
        );

    [Fact]
    public async Task TakesWhatTheConstructorTakes() =>
        Assert.Equal(
            """["Store repo","Log log"]""",
            (
                await new PostStepShapes("InRepo")
                    .Yield()
            )[0]?[3]
                ?.ToJsonString()
        );

    [Fact]
    public async Task LeavesOutWhatIsNoStep() =>
        Assert.Equal(
            ["BlankPost"],
            (
                await new PostStepShapes("Refusal", "BlankPost", "Unknown")
                    .Yield()
            ).AsArray()
                .Select(shape => (string?)shape?[0])
        );

    [Fact]
    public void ShapesAClassWhoseDocumentedPartNamesNoEnvelope() =>
        Assert.Equal(
            ["IEffect"],
            new ShapesDrawing(
                new NearestDeclarations(
                    new SourceDeclarations(
                        new ParsedSources(
                            [
                                """
                                public sealed partial class InRepo(Store repo) : EffectEnvelope<Post>(_ => { });
                                /// <summary>The post kept in the repo.</summary>
                                public sealed partial class InRepo;
                                """
                            ]
                        )
                    ),
                    ""
                ),
                new ClassDocs([]),
                ["InRepo"]
            ).Json()
                .AsArray()
                .Select(shape => (string?)shape?[1])
        );
}
