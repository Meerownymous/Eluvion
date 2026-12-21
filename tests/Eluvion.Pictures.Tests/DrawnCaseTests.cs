using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class DrawnCaseTests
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
    public void ShowsWhereAStepThrew() =>
        Assert.Equal(
            "throws IOException: down",
            (string?)new DrawnCase(
                new Chain(
                    [
                        new Ring("post", "seed", "await post.AsSeed()"),
                        new Ring(
                            "InRepo",
                            "effect",
                            ".Effect(new InRepo(repo))",
                            Doc: new Doc("InRepo(Store repo)", "An effect that adds the post it is given to the given repo.")
                        )
                    ],
                    [],
                    [],
                    []
                ),
                new Picture(
                    "stores",
                    new DeserializedScalar<List<PicturedPassage>>("""[{"step":"InRepo","deed":"Threw","value":"IOException: down"}]""")
                        .Value(),
                    "Creation",
                    Escaped: "IOException"
                ),
                new SourceClassDocs([])
            ).Case()["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void EndsInWhatEscaped() =>
        Assert.Equal(
            ["IOException"],
            new DrawnCase(
                new Chain([], [], [], []),
                new Picture("breaks", [], "Creation", Escaped: "IOException"),
                new SourceClassDocs([])
            ).End()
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
    public void NamesTheFactOfAMatchingWhoseArgumentHasALineOfItsOwn() =>
        Assert.StartsWith(
            "PostedIn holds",
            (string?)new DrawnCase(
                new Chain(
                    [
                        new Ring("posts", "seed", "await posts.AsSeed()"),
                        new Ring("Matching", "flow", ".Matching(\n    new PostedIn(timeline)\n)")
                    ],
                    [],
                    [],
                    []
                ),
                new Picture(
                    "posts",
                    new DeserializedScalar<List<PicturedPassage>>("""[{"step":"Matching","deed":"Yielded","value":"Post"}]""")
                        .Value(),
                    "Reading",
                    "Post"
                ),
                new SourceClassDocs([])
            ).Case()["runs"]?[0]?["out"]?["1"]
        );
}
