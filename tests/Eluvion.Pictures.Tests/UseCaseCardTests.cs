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
            new Chain(
                [
                    new Ring("WishedTag", "seed", ""),
                    new Ring("InBranch", "effect", "")
                ],
                [],
                [],
                ["Tag", "NoSuchPost", "Stale"]
            ),
            ends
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
        Assert.Equal(
            true,
            (bool?)Card("UseCases.Posts.Tagging", [])["writes"]
        );

    [Fact]
    public void CountsTheRuns() =>
        Assert.Equal(
            2,
            (int?)Card("UseCases.Posts.Tagging", ["Tag { TagId = 3d9b… }", "Stale"])["runs"]
        );

    [Fact]
    public void MarksTheOutcomesTheRunsReach() =>
        Assert.Equal(
            """[{"y":"Tag","hit":true},{"y":"NoSuchPost","hit":true},{"y":"Stale","hit":false}]""",
            Card("UseCases.Posts.Tagging", ["Tag { TagId = 3d9b… }", "NoSuchPost { PostId = 0a1c… }"])["outs"]
                ?.ToJsonString()
        );
}
