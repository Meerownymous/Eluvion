using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The case drawn of a posting verified against a blank post, of a run through the passages given as JSON.</summary>
public sealed class DrawnPosting(string passages) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(() =>
    {
        var passed = new DeserializedScalar<List<PicturedPassage>>(passages)
            .Value();
        return new RunDrawing(
            new Chain(
                [
                    new Ring("WishedPost", "seed", "await new WishedPost(wish)", new Doc(), new Doc(), [], [], [], []),
                    new Ring("VerifiedAgainst", "craft", ".VerifiedAgainst(new BlankPost(wish))", new Doc(), new Doc(), [], [], [], [], "CraftSwitch"),
                    new Ring("InRepo", "effect", ".Effect(new InRepo(repo))", new Doc(), new Doc(), [], [], [], [])
                ],
                [],
                [],
                []
            ),
            new Picture("posts", passed, "Posting", passed[^1].Value),
            new SourceClassDocs([])
        ).Json()
            .AsObject();
    })
);
