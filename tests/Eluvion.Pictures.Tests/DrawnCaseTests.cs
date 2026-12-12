using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class DrawnCaseTests
{
    [Fact]
    public void TellsWhatAStepDidFromItsDocComment() =>
        Assert.Equal(
            "adds the post it is given to the given repo",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"Creation","deed":"Yielded","value":"Post"}]""")["runs"]![0]!["out"]!["1"]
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
            (string?)Drawn("""[{"step":"InRepo","deed":"Threw","value":"IOException: down"}]""", escaped: true)["runs"]![0]!["out"]!["1"]
        );

    [Fact]
    public void LetsTheSeedHandOutWhatTheFirstStepTook() =>
        Assert.Equal(
            "Post",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")["runs"]![0]!["v"]!["0"]
        );

    [Fact]
    public void EndsARefusedRunAtItsRefusals() =>
        Assert.Equal(
            "Unacceptable",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"BlankPost","deed":"Yielded","value":"OptFull"},{"step":"CraftSwitch","deed":"Yielded","value":"Unacceptable"}]""")["runs"]![0]!["v"]!["1"]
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
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Post"}]""")["runs"]![0]!["out"]!["1"]
        );

    [Fact]
    public void SaysWhichRefusalAnswered() =>
        Assert.Equal(
            "a refusal answers: Unacceptable",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Unacceptable"}]""")["runs"]![0]!["out"]!["1"]
        );

    [Fact]
    public void LeavesOutTheWayOutOfAnAcceptedRun() =>
        Assert.DoesNotContain(
            "Stored",
            (string?)Verified("""[{"step":"CraftSwitch","deed":"Took","value":"Post"},{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"CraftSwitch","deed":"Yielded","value":"Stored"}]""")["runs"]![0]!["out"]!["1"]
        );

    [Fact]
    public void NamesTheFactOfAMatchingWhoseArgumentHasALineOfItsOwn() =>
        Assert.StartsWith(
            "PostedIn holds",
            (string?)new DrawnCase(
                new JsonObject
                {
                    ["s"] = new JsonArray(
                        new JsonObject { ["n"] = "posts", ["k"] = "seed", ["c"] = "await posts.AsSeed()" },
                        new JsonObject { ["n"] = "Matching", ["k"] = "flow", ["c"] = ".Matching(\n    new PostedIn(timeline)\n)" }
                    )
                },
                new JsonObject
                {
                    ["title"] = "posts",
                    ["useCase"] = "Reading",
                    ["passages"] = JsonNode.Parse("""[{"step":"Matching","deed":"Yielded","value":"Post"}]"""),
                    ["result"] = "Post"
                },
                new Docs([])
            )
                .Case()["runs"]![0]!["out"]!["1"]
        );

    private static JsonObject Verified(string passages)
    {
        var chain = new JsonObject
        {
            ["s"] = new JsonArray(
                new JsonObject { ["n"] = "WishedPost", ["k"] = "seed", ["c"] = "await new WishedPost(wish)" },
                new JsonObject { ["n"] = "VerifiedAgainst", ["k"] = "craft", ["c"] = ".VerifiedAgainst(new BlankPost(wish))", ["step"] = "CraftSwitch" },
                new JsonObject { ["n"] = "InRepo", ["k"] = "effect", ["c"] = ".Effect(new InRepo(repo))" }
            )
        };
        var picture = new JsonObject { ["title"] = "posts", ["useCase"] = "Posting", ["passages"] = JsonNode.Parse(passages) };
        picture["result"] = (string)JsonNode.Parse(passages)!
            .AsArray()[^1]!["value"]!;
        return new DrawnCase(
            chain,
            picture,
            new Docs([])
        )
            .Case();
    }

    private static JsonObject Drawn(string passages, bool escaped = false)
    {
        var chain = new JsonObject
        {
            ["s"] = new JsonArray(
                new JsonObject { ["n"] = "post", ["k"] = "seed", ["c"] = "await post.AsSeed()" },
                new JsonObject
                {
                    ["n"] = "InRepo", ["k"] = "effect", ["c"] = ".Effect(new InRepo(repo))",
                    ["doc"] = new JsonObject { ["sig"] = "InRepo(Store repo)", ["txt"] = "An effect that adds the post it is given to the given repo." }
                }
            )
        };
        var picture = new JsonObject { ["title"] = "stores", ["useCase"] = "Creation", ["passages"] = JsonNode.Parse(passages) };
        picture[escaped ? "escaped" : "result"] = escaped ? "IOException" : "Post";
        return new DrawnCase(
            chain,
            picture,
            new Docs([])
        )
            .Case();
    }
}
