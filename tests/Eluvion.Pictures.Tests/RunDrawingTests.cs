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
            (string?)new RunDrawing(new Chain([], [], [], []), new Picture("breaks", [], "Creation", Escaped: "IOException"), new ClassDocs([]))
                .Json()["end"]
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
                await new DrawnRun(
                    "Reading",
                    """[{"step":"Matching","deed":"Yielded","value":"Post"}]""",
                    new Ring("posts", "seed", "await posts.AsSeed()"),
                    new Ring("Matching", "flow", ".Matching(\n    new PostedIn(timeline)\n)")
                ).Yield()
            )["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void DescribesTheFactOfAMatchingByTheClassOfAsManyArguments() =>
        Assert.Equal(
            "Held holds (yields a post of the timeline), Post travels on",
            (string?)new RunDrawing(
                new Chain(
                    [
                        new Ring("posts", "seed", "await posts.AsSeed()"),
                        new Ring("Matching", "flow", ".Matching(\n    new Held<Post>(timeline)\n)")
                    ],
                    [],
                    [],
                    []
                ),
                new Picture("reads", [new PicturedPassage("Matching", "Yielded", "Post")], "Reading", "Post"),
                new ClassDocs(
                    new ParsedSources(
                        [
                            """
                            /// <summary>Any value.</summary>
                            public sealed class Held(Timeline timeline);
                            /// <summary>A post of the timeline.</summary>
                            public sealed class Held<T>(Timeline timeline);
                            """
                        ]
                    )
                )
            ).Json()["runs"]?[0]?["out"]?["1"]
        );
}
