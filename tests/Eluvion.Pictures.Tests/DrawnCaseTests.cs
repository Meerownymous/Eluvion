using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class DrawnCaseTests
{
    [Fact]
    public void TellsWhatAStepDidFromItsDocComment() =>
        Assert.Equal(
            "adds the post it is given to the given repo",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"Creation","deed":"Yielded","value":"Post"}]""")["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void ShowsWhatCameOut() =>
        Assert.Equal(
            "Post",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")["end"]
        );

    [Fact]
    public void ShowsWhereAStepThrew() =>
        Assert.Equal(
            "throws IOException: down",
            (string?)Drawn("""[{"step":"InRepo","deed":"Threw","value":"IOException: down"}]""", escaped: true)["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void EndsInWhatEscaped() =>
        Assert.Equal(
            ["IOException"],
            new DrawnCase(
                new Chain([], [], [], []),
                new Picture("breaks", [], "Creation", Escaped: "IOException"),
                new Docs([])
            )
                .End()
        );

    [Fact]
    public void LetsTheSeedHandOutWhatTheFirstStepTook() =>
        Assert.Equal(
            "Post",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")["runs"]?[0]?["v"]?["0"]
        );

    [Fact]
    public void EndsARefusedRunAtItsRefusals() =>
        Assert.Equal(
            "Unacceptable",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"BlankPost","deed":"Yielded","value":"OptFull"},{"step":"CraftSwitch","deed":"Yielded","value":"Unacceptable"}]""")["runs"]?[0]?["v"]?["1"]
        );

    [Fact]
    public void LetsAnAcceptedRunPassItsRefusals() =>
        Assert.Equal(
            "Post",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"BlankPost","deed":"Yielded","value":"OptEmpty"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Post"}]""")["end"]
        );

    [Fact]
    public void LetsTheValuePassTheRefusalsOfAnAcceptedRun() =>
        Assert.Equal(
            "no refusal answers, Post travels on",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Post"}]""")["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void SaysWhichRefusalAnswered() =>
        Assert.Equal(
            "a refusal answers: Unacceptable",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Unacceptable"}]""")["runs"]?[0]?["out"]?["1"]
        );

    [Fact]
    public void LeavesOutTheWayOutOfAnAcceptedRun() =>
        Assert.DoesNotContain(
            "Stored",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Stored"}]""")["runs"]?[0]?["out"]?["1"]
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
                    Passages("""[{"step":"Matching","deed":"Yielded","value":"Post"}]"""),
                    "Reading",
                    "Post"
                ),
                new Docs([])
            )
                .Case()["runs"]?[0]?["out"]?["1"]
        );

    private static IReadOnlyList<PicturedPassage> Passages(string passages) =>
        new DeserializedScalar<List<PicturedPassage>>(passages)
            .Value();

    private static JsonObject Verified(string passages) =>
        new DrawnCase(
            new Chain(
                [
                    new Ring("WishedPost", "seed", "await new WishedPost(wish)"),
                    new Ring("VerifiedAgainst", "craft", ".VerifiedAgainst(new BlankPost(wish))", Step: "CraftSwitch"),
                    new Ring("InRepo", "effect", ".Effect(new InRepo(repo))")
                ],
                [],
                [],
                []
            ),
            new Picture(
                "posts",
                Passages(passages),
                "Posting",
                Passages(passages)[^1].Value
            ),
            new Docs([])
        )
            .Case();

    private static JsonObject Drawn(string passages, bool escaped = false) =>
        new DrawnCase(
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
            escaped
                ? new Picture(
                    "stores",
                    Passages(passages),
                    "Creation",
                    Escaped: "IOException"
                )
                : new Picture(
                    "stores",
                    Passages(passages),
                    "Creation",
                    "Post"
                ),
            new Docs([])
        )
            .Case();
}
