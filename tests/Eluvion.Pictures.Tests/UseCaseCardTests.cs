using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class UseCaseCardTests
{
    private static JsonObject Card(string place, string[] ends) =>
        new UseCaseCard(
            "PostTagging",
            place,
            "Labels a post.",
            new JsonObject
            {
                ["s"] = new JsonArray(
                    new JsonObject { ["n"] = "WishedTag", ["k"] = "seed" },
                    new JsonObject { ["n"] = "InBranch", ["k"] = "effect" }
                ),
                ["yields"] = new JsonArray("Tag", "NoSuchPost", "Stale")
            },
            new JsonObject(
                ends.Select((end, i) => KeyValuePair.Create($"c{i}", (JsonNode?)new JsonObject { ["end"] = end }))
            )
        )
            .Card();

    [Fact]
    public void TakesTheFirstFolderUnderTheUseCasesAsItsEntity() =>
        Assert.Equal(
            "Posts",
            (string?)Card("Discussion.UseCases.Posts.Tagging", [])["ent"]
        );

    [Fact]
    public void TakesWhatStandsAboveTheUseCasesAsItsPart() =>
        Assert.Equal(
            "Discussion",
            (string?)Card("Discussion.UseCases.Posts.Tagging", [])["ctx"]
        );

    [Fact]
    public void WritesWhereAStepActs() =>
        Assert.True(
            (bool)Card("UseCases.Posts.Tagging", [])["writes"]!
        );

    [Fact]
    public void MarksTheOutcomesTheRunsReach() =>
        Assert.Equal(
            ["Tag", "NoSuchPost"],
            Card("UseCases.Posts.Tagging", ["Tag { TagId = 3d9b… }", "NoSuchPost { PostId = 0a1c… }"])["outs"]!
                .AsArray()
                .Where(outcome => (bool)outcome!["hit"]!)
                .Select(outcome => (string?)outcome!["y"])
        );
}
