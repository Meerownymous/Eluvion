using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class CardDrawingTests
{
    [Fact]
    public async Task TakesTheFirstFolderUnderTheUseCasesAsItsEntity() =>
        Assert.Equal(
            "Posts",
            (string?)(
                await new TaggingCard("Discussion.UseCases.Posts.Tagging", [])
                    .Yield()
            )["ent"]
        );

    [Fact]
    public async Task TakesWhatStandsAboveTheUseCasesAsItsPart() =>
        Assert.Equal(
            "Discussion",
            (string?)(
                await new TaggingCard("Discussion.UseCases.Posts.Tagging", [])
                    .Yield()
            )["ctx"]
        );

    [Fact]
    public async Task WritesWhereAStepActs() =>
        Assert.Equal(
            true,
            (bool?)(
                await new TaggingCard("UseCases.Posts.Tagging", [])
                    .Yield()
            )["writes"]
        );

    [Fact]
    public async Task CountsTheRuns() =>
        Assert.Equal(
            2,
            (int?)(
                await new TaggingCard("UseCases.Posts.Tagging", ["Tag { TagId = 3d9b… }", "Stale"])
                    .Yield()
            )["runs"]
        );

    [Fact]
    public async Task MarksTheOutcomesTheRunsReach() =>
        Assert.Equal(
            """[{"y":"Tag","hit":true},{"y":"NoSuchPost","hit":true},{"y":"Stale","hit":false}]""",
            (
                await new TaggingCard("UseCases.Posts.Tagging", ["Tag { TagId = 3d9b… }", "NoSuchPost { PostId = 0a1c… }"])
                    .Yield()
            )["outs"]
                ?.ToJsonString()
        );
}
