using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class RunDrawingTests
{
    [Fact]
    public async Task TellsWhatAStepDidFromItsDocComment() =>
        Assert.Equal(
            "adds the post it is given to the given repo",
            (string?)(
                await new DrawnCreation("""[{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"Creation","deed":"Yielded","value":"Post"}]""")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task ShowsWhatCameOut() =>
        Assert.Equal(
            "Post",
            (string?)(
                await new DrawnCreation("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")
                    .Yield()
            )["end"]
        );

    [Fact]
    public async Task ShowsWhereAStepThrew() =>
        Assert.Equal(
            "throws IOException: down",
            (string?)(
                await new DrawnCreation("""[{"step":"InRepo","deed":"Threw","value":"IOException: down"}]""")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void EndsInWhatEscaped() =>
        Assert.Equal(
            "IOException",
            (string?)new RunDrawing(new Chain([], [], [], []), new Picture("breaks", [], "Creation", Escaped: "IOException"))
                .Json()["end"]
        );

    [Fact]
    public async Task DrawsAStepThatPassesOnALaterAttemptAsOneRun() =>
        Assert.DoesNotContain(
            "pulls again",
            $"{
                await new DrawnCreation(
                    """
                    [
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"InRepo","deed":"Acted","value":"Post"},
                        {"step":"Creation","deed":"Yielded","value":"Post"}
                    ]
                    """
                ).Yield()
            }"
        );

    [Fact]
    public async Task LeavesTheEscapeOutWhereALaterAttemptPassed() =>
        Assert.Equal(
            "adds the post it is given to the given repo",
            (string?)(
                await new DrawnCreation(
                    """
                    [
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"InRepo","deed":"Acted","value":"Post"},
                        {"step":"Creation","deed":"Yielded","value":"Post"}
                    ]
                    """
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task ShowsTheValueThatTookThePlaceOfAFailure() =>
        Assert.Equal(
            "throws IOException: down, and Draft takes its place",
            (string?)(
                await new DrawnCreation(
                    """
                    [
                        {"step":"InRepo","deed":"Took","value":"Post"},
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"Fallback","deed":"Yielded","value":"Draft"},
                        {"step":"BackFalling","deed":"Yielded","value":"Draft"},
                        {"step":"Creation","deed":"Yielded","value":"Draft"}
                    ]
                    """
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task ShowsTheCaseMadeOfAFailure() =>
        Assert.Equal(
            "throws IOException: down, and Unreachable takes its place",
            (string?)(
                await new DrawnCreation(
                    """
                    [
                        {"step":"InRepo","deed":"Took","value":"Post"},
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"FailureAsCase","deed":"Yielded","value":"Unreachable"},
                        {"step":"Creation","deed":"Yielded","value":"Unreachable"}
                    ]
                    """
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task LetsTheLastAttemptEscape() =>
        Assert.Equal(
            1,
            (int?)(
                await new DrawnCreation(
                    """
                    [
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"Retrying","deed":"Threw","value":"IOException: down"},
                        {"step":"Creation","deed":"Threw","value":"IOException"}
                    ]
                    """
                ).Yield()
            )["runs"]?[0]?["esc"]
        );

    [Fact]
    public async Task ShowsTheStepThatThrewBehindAFailureThatWasMet() =>
        Assert.Equal(
            "throws TimeoutException: late",
            (string?)(
                await new DrawnRun(
                    "Creation",
                    """
                    [
                        {"step":"PostText","deed":"Threw","value":"IOException: down"},
                        {"step":"BackFalling","deed":"Yielded","value":"Draft"},
                        {"step":"InRepo","deed":"Threw","value":"TimeoutException: late"},
                        {"step":"Creation","deed":"Threw","value":"TimeoutException"}
                    ]
                    """,
                    new Ring("post", "seed", "await post.AsSeed()"),
                    new Ring("PostText", "craft", ".CraftOrFallback(new PostText(), new Draft())"),
                    new Ring("InRepo", "effect", ".Effect(new InRepo(repo))")
                ).Yield()
            )["runs"]?[0]?["out"]?["2"]
        );

    [Fact]
    public async Task KeepsTheDecoratorOfACallApartFromARingOfItsName() =>
        Assert.Equal(
            "Every ring does its part, and out comes Text.",
            (string?)(
                await new DrawnRun(
                    "Creation",
                    """
                    [
                        {"step":"Retrying","deed":"Took","value":"Post"},
                        {"step":"PostText","deed":"Took","value":"Post"},
                        {"step":"PostText","deed":"Yielded","value":"Text"},
                        {"step":"Retrying","deed":"Yielded","value":"Text"},
                        {"step":"Retrying","deed":"Acted","value":"Text"},
                        {"step":"Creation","deed":"Yielded","value":"Text"}
                    ]
                    """,
                    new Ring("post", "seed", "await post.AsSeed()"),
                    new Ring("PostText", "craft", ".CraftOrRetry(new PostText(), 3)"),
                    new Ring("Retrying", "effect", ".Effect(new Retrying<Text>(new InRepo(repo), 3))")
                ).Yield()
            )["runs"]?[0]?["say"]?[1]
        );

    [Fact]
    public async Task ShowsWhatTheLastAttemptThrew() =>
        Assert.Equal(
            "throws TimeoutException: late",
            (string?)(
                await new DrawnRun(
                    "Creation",
                    """
                    [
                        {"step":"InRepo","deed":"Threw","value":"IOException: down"},
                        {"step":"InRepo","deed":"Threw","value":"TimeoutException: late"},
                        {"step":"Retrying","deed":"Threw","value":"TimeoutException: late"},
                        {"step":"Creation","deed":"Threw","value":"TimeoutException"}
                    ]
                    """,
                    new Ring("post", "seed", "await post.AsSeed()"),
                    new Ring("InRepo", "effect", ".EffectOrRetry(new InRepo(repo), 2)")
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task ShowsWhatTheFallbackThrew() =>
        Assert.Equal(
            "throws TimeoutException: late",
            (string?)(
                await new DrawnRun(
                    "Creation",
                    """
                    [
                        {"step":"BackFalling","deed":"Took","value":"Post"},
                        {"step":"PostText","deed":"Took","value":"Post"},
                        {"step":"PostText","deed":"Threw","value":"IOException: down"},
                        {"step":"CachedText","deed":"Took","value":"Post"},
                        {"step":"CachedText","deed":"Threw","value":"TimeoutException: late"},
                        {"step":"BackFalling","deed":"Threw","value":"TimeoutException: late"},
                        {"step":"Creation","deed":"Threw","value":"TimeoutException"}
                    ]
                    """,
                    new Ring("post", "seed", "await post.AsSeed()"),
                    new Ring("PostText", "craft", ".CraftOrFallback(new PostText(), new CachedText())")
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task LetsTheSeedHandOutWhatTheFirstStepTook() =>
        Assert.Equal(
            "Post",
            (string?)(
                await new DrawnCreation("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")
                    .Yield()
            )["runs"]?[0]?["v"]?["0"]
        );

    [Fact]
    public async Task EndsARefusedRunAtItsRefusals() =>
        Assert.Equal(
            "Unacceptable",
            (string?)(
                await new DrawnPosting("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"BlankPost","deed":"Yielded","value":"OptFull"},{"step":"CraftSwitch","deed":"Yielded","value":"Unacceptable"}]""")
                    .Yield()
            )["runs"]?[0]?["v"]?["1"]
        );

    [Fact]
    public async Task LetsAnAcceptedRunPassItsRefusals() =>
        Assert.Equal(
            "Post",
            (string?)(
                await new DrawnPosting("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"BlankPost","deed":"Yielded","value":"OptEmpty"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Post"}]""")
                    .Yield()
            )["end"]
        );

    [Fact]
    public async Task LetsTheValuePassTheRefusalsOfAnAcceptedRun() =>
        Assert.Equal(
            "no refusal answers, Post travels on",
            (string?)(
                await new DrawnPosting("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Post"}]""")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task SaysWhichRefusalAnswered() =>
        Assert.Equal(
            "a refusal answers: Unacceptable",
            (string?)(
                await new DrawnPosting("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Unacceptable"}]""")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task LeavesOutTheWayOutOfAnAcceptedRun() =>
        Assert.DoesNotContain(
            "Stored",
            (string?)(
                await new DrawnPosting("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Stored"}]""")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task NamesTheFactOfAMatchingWhoseArgumentHasALineOfItsOwn() =>
        Assert.StartsWith(
            "PostedIn holds",
            (string?)(
                await new DrawnMatching("\n    new PostedIn(timeline)\n", "")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task DescribesTheFactOfAMatchingByTheClassOfAsManyArguments() =>
        Assert.Equal(
            "Held holds (yields a post of the timeline), Post travels on",
            (string?)(
                await new DrawnMatching(
                    "new Held<Post>(timeline)",
                    """
                    /// <summary>Any value.</summary>
                    public sealed class Held(Timeline timeline);
                    /// <summary>A post of the timeline.</summary>
                    public sealed class Held<T>(Timeline timeline);
                    """
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task DescribesTheEffectOfAnAllAttempted() =>
        Assert.Equal(
            "InArchive runs on every value (archives the post)",
            (string?)(
                await new DrawnArchiving("/// <summary>Effect that archives the post.</summary>")
                    .Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task NamesTheEffectOfAnAllAttemptedThatFails() =>
        Assert.Equal(
            "InArchive runs on every value, and AllAttempted throws AggregateException",
            (string?)(
                await new DrawnArchiving(
                    "",
                    """[{"step":"AllAttempted","deed":"Threw","value":"AggregateException"}]"""
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public async Task DrawsEachAttemptOfARetryAsARun() =>
        Assert.Equal(
            2,
            (
                await new DrawnRepeatedTagging().Yield()
            )["runs"]
                ?.AsArray()
                .Count
        );

    [Fact]
    public async Task TellsThatAnAttemptEndedOutdated() =>
        Assert.Equal(
            "Wish runs through, and out comes Conflict, which is outdated.",
            (string?)(
                await new DrawnRepeatedTagging().Yield()
            )["runs"]?[0]?["say"]?[1]
        );

    [Fact]
    public async Task TellsThatTheChainRunsAgain() =>
        Assert.Equal(
            "The chain runs again. Wish runs through, and out comes Success.",
            (string?)(
                await new DrawnRepeatedTagging().Yield()
            )["runs"]?[1]?["say"]?[0]
        );

    [Fact]
    public async Task ShowsWhatEachStepDidInTheNextAttempt() =>
        Assert.Equal(
            ["1", "2", "3"],
            (
                await new DrawnRepeatedTagging().Yield()
            )["runs"]?[1]?["out"]
                ?.AsObject()
                .Select(ring => ring.Key)
        );
}
