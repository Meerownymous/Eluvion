using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class DrawnCaseTests
{
    [Fact]
    public void TellsWhatAStepDidFromItsDocComment()
        => Assert.Equal(
            "adds the post it is given to the given repo",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"},{"step":"Creation","deed":"Yielded","value":"Post"}]""")["runs"]![0]!["out"]!["1"]
        );

    [Fact]
    public void ShowsWhatCameOut()
        => Assert.Equal("Post", (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")["end"]);

    [Fact]
    public void ShowsWhereAStepThrew()
        => Assert.Equal(
            "throws IOException: down",
            (string?)Drawn("""[{"step":"InRepo","deed":"Threw","value":"IOException: down"}]""", escaped: true)["runs"]![0]!["out"]!["1"]
        );

    [Fact]
    public void LetsTheSeedHandOutWhatTheFirstStepTook()
        => Assert.Equal(
            "Post",
            (string?)Drawn("""[{"step":"InRepo","deed":"Acted","value":"Post"}]""")["runs"]![0]!["v"]!["0"]
        );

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
        return new DrawnCase(chain, picture, new Docs([])).Case();
    }
}
