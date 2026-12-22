using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;

namespace Eluvion.Pictures.Tests;

/// <summary>The card of a tagging in the given place, of runs that ended in the listed values.</summary>
public sealed class TaggingCard(string place, string[] ends) : SeedEnvelope<JsonObject>(
    new AsSeed<JsonObject>(() =>
        new UseCaseCard(
            "PostTagging",
            place,
            "Labels a post.",
            new Chain(
                [
                    new Ring("WishedTag", "seed", "", new Doc(), new Doc(), [], [], [], []),
                    new Ring("InBranch", "effect", "", new Doc(), new Doc(), [], [], [], [])
                ],
                [],
                [],
                ["Tag", "NoSuchPost", "Stale"]
            ),
            ends
        ).Card()
    )
);
