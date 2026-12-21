using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class TestSourcesTests
{
    [Fact]
    public async Task ReadsTheTestThatPicturesTheUseCase() =>
        Assert.Equal(
            "[Fact]\npublic async Task IsStaleWhereTheCommitIsStale()\n    => Assert.True((await new PostTagging(branch).Pictured(\"Is stale where the commit is stale\").Yield(new(ownerId, postId, \"trip\"))).IsT3);",
            (
                await new StaleCommitTestSources()
                    .Yield()
            )[new TitledRun("PostTagging", "Is stale where the commit is stale")]
                .Source
        );

    [Fact]
    public async Task TellsTestsOfTheSameTitleApartByTheirUseCase() =>
        Assert.Contains(
            "var memory = new StandInMemory();",
            (
                await new StaleCommitTestSources()
                    .Yield()
            )[new TitledRun("PostDeletion", "Is stale where the commit is stale")]
                .Source
        );

    [Fact]
    public async Task HasNoTestForATitleNoTestPictures() =>
        Assert.False(
            (
                await new StaleCommitTestSources()
                    .Yield()
            ).ContainsKey(
                new TitledRun("PostTagging", "Keeps the tag")
            )
        );

    [Fact]
    public async Task ListsTheRunsItsTestsPicture() =>
        Assert.Equal(
            [
                new TitledRun("PostDeletion", "Is stale where the commit is stale"),
                new TitledRun("PostTagging", "Is stale where the commit is stale")
            ],
            (
                await new StaleCommitTestSources()
                    .Yield()
            ).Keys
                .OrderBy(run => run.UseCase)
        );
}
