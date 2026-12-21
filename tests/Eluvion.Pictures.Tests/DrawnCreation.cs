using System.Text.Json.Nodes;
using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The case drawn of a creation that stores a post, of a run through the passages given as JSON.</summary>
public sealed class DrawnCreation(string passages) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(() =>
        new RunDrawing(
            new Chain(
                [
                    new Ring("post", "seed", "await post.AsSeed()", new Doc(), new Doc(), [], [], [], []),
                    new Ring(
                        "InRepo",
                        "effect",
                        ".Effect(new InRepo(repo))",
                        new Doc("InRepo(Store repo)", "An effect that adds the post it is given to the given repo."),
                        new Doc(),
                        [],
                        [],
                        [],
                        []
                    )
                ],
                [],
                [],
                []
            ),
            new Picture(
                "stores",
                new DeserializedScalar<List<PicturedPassage>>(passages)
                    .Value(),
                "Creation",
                "Post"
            ),
            new SourceClassDocs([])
        ).Json()
            .AsObject()
    )
);
