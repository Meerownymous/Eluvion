using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>Card of a tagging in the given place, for runs with the listed results.</summary>
public sealed class TaggingCard(string place, string[] results) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(() =>
        new CardDrawing(
            "PostTagging",
            place,
            "Labels a post.",
            new Chain(
                [
                    new Ring("WishedTag", "seed", ""),
                    new Ring("InBranch", "effect", "")
                ],
                [],
                [],
                ["Tag", "NoSuchPost", "Stale"]
            ),
            results.Select(result => new Picture("tags", [], "PostTagging", result))
                .ToList()
        ).Json()
            .AsObject()
    )
);
