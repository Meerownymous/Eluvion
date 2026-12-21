using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class TestSourcesTests
{
    [Fact]
    public async Task ReadsTheTestThatPicturesTheUseCase() =>
        Assert.Equal(
            "[Fact]\npublic async Task IsStaleWhereTheCommitIsStale()\n    => Assert.True((await new PostTagging(wish, branch).Pictured(\"Is stale where the commit is stale\").Yield()).IsT3);",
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
    public void ReadsTheTestThatPicturesAStretch() =>
        Assert.Contains(
            "using (new Pictured(\"Keeps the tag\"))",
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public sealed class PostTaggingTests
                        {
                            [Fact]
                            public async Task KeepsTheTag()
                            {
                                using (new Pictured("Keeps the tag"))
                                    await new PostTagging(wish, branch).Yield();
                            }
                        }
                        """
                    )
                ]
            )[new TitledRun("PostTagging", "Keeps the tag")]
                .Source
        );

    [Fact]
    public void TellsStretchesOfTheSameTitleApartByTheUseCaseTheyMake() =>
        Assert.Contains(
            "new PostDeletion(",
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public sealed class Tests
                        {
                            [Fact]
                            public async Task IsStale()
                            {
                                using var picture = new Pictured("Is stale");
                                await new PostTagging(wish, branch).Yield();
                            }

                            [Fact]
                            public async Task IsStaleToo()
                            {
                                using var picture = new Pictured("Is stale");
                                await new PostDeletion(wish, branch).Yield();
                            }
                        }
                        """
                    )
                ]
            )[new TitledRun("PostDeletion", "Is stale")]
                .Source
        );

    [Fact]
    public void PicturesAUsingDeclarationToTheEndOfItsBlock() =>
        Assert.Equal(
            (4, 7),
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public sealed class Tests
                        {
                            [Fact]
                            public async Task IsStale()
                            {
                                var branch = new StaleAnsweringMemorizing(memory);
                                using var picture = new Pictured("Is stale");
                                Assert.True(
                                    (await new PostTagging(wish, branch).Yield()).IsT3
                                );
                            }
                        }
                        """
                    )
                ]
            )[new TitledRun("PostTagging", "Is stale")]
                .Lines
        );

    [Fact]
    public void PicturesTheStatementOfAUsingStatement() =>
        Assert.Equal(
            (4, 5),
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public sealed class Tests
                        {
                            [Fact]
                            public async Task Fails()
                            {
                                var psp = new Log();
                                using (new Pictured("Fails"))
                                    await Record.ExceptionAsync(() => new Approval(psp).Yield());
                                Assert.Equal(["refunded"], psp.Lines);
                            }
                        }
                        """
                    )
                ]
            )[new TitledRun("Approval", "Fails")]
                .Lines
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

    [Fact]
    public void ListsAStretchUnderTheUseCaseItMakes() =>
        Assert.Equal(
            [
                new TitledRun("PostTagging", "Keeps the tag")
            ],
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public sealed class PostTaggingTests
                        {
                            [Fact]
                            public async Task KeepsTheTag()
                            {
                                using (new Pictured("Keeps the tag"))
                                    await new PostTagging(wish, branch).Yield();
                            }
                        }
                        """
                    )
                ]
            ).Keys
        );
}
