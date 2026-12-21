using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class TestSourcesTests
{
    [Fact]
    public async Task ReadsTheTestThatPicturesTheUseCase() =>
        Assert.Equal(
            ["[Fact]\npublic async Task IsStaleWhereTheCommitIsStale()\n    => Assert.True((await new PostTagging(wish, branch).Pictured(\"Is stale where the commit is stale\").Yield()).IsT3);"],
            await new StaleCommitTestSources("PostTagging", "Is stale where the commit is stale")
                .Yield()
        );

    [Fact]
    public async Task TellsTestsOfTheSameTitleApartByTheirUseCase() =>
        Assert.Contains(
            "var memory = new StandInMemory();",
            string.Concat(
                await new StaleCommitTestSources("PostDeletion", "Is stale where the commit is stale")
                    .Yield()
            )
        );

    [Fact]
    public void ReadsTheTestThatPicturesAStretch() =>
        Assert.Contains(
            "using (new Pictured(\"Keeps the tag\"))",
            string.Concat(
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
                ).Of("PostTagging", "Keeps the tag")
            )
        );

    [Fact]
    public void TellsStretchesOfTheSameTitleApartByTheUseCaseTheyMake() =>
        Assert.Contains(
            "new PostDeletion(",
            string.Concat(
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
                ).Of("PostDeletion", "Is stale")
            )
        );

    [Fact]
    public void PicturesAUsingDeclarationToTheEndOfItsBlock() =>
        Assert.Equal(
            [(4, 7)],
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
            ).Stretch("PostTagging", "Is stale")
        );

    [Fact]
    public void PicturesTheStatementOfAUsingStatement() =>
        Assert.Equal(
            [(4, 5)],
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
            ).Stretch("Approval", "Fails")
        );

    [Fact]
    public async Task HasNoTestForATitleNoTestPictures() =>
        Assert.Empty(
            await new StaleCommitTestSources("PostTagging", "Keeps the tag")
                .Yield()
        );
}
