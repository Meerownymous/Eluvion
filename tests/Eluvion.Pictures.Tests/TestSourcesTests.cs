using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class TestSourcesTests
{
    private const string TESTS = """
        public sealed class PostTaggingTests
        {
            [Fact]
            public async Task IsStaleWhereTheCommitIsStale()
                => Assert.True((await new PostTagging(wish, branch).Pictured("Is stale where the commit is stale").Yield()).IsT3);
        }

        public sealed class PostDeletionTests
        {
            [Fact]
            public async Task IsStaleWhereTheCommitIsStale()
            {
                var memory = new StandInMemory();
                Assert.True((await new Pictured<Deleted>("Is stale where the commit is stale", new PostDeletion(wish, branch)).Yield()).IsT2);
            }
        }
        """;

    [Fact]
    public void ReadsTheTestThatPicturesTheUseCase() =>
        Assert.Equal(
            ["[Fact]\npublic async Task IsStaleWhereTheCommitIsStale()\n    => Assert.True((await new PostTagging(wish, branch).Pictured(\"Is stale where the commit is stale\").Yield()).IsT3);"],
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(TESTS)
                ]
            )
                .Of("PostTagging", "Is stale where the commit is stale")
        );

    [Fact]
    public void TellsTestsOfTheSameTitleApartByTheirUseCase() =>
        Assert.Contains(
            "var memory = new StandInMemory();",
            string.Concat(
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(TESTS)
                ]
            )
                .Of("PostDeletion", "Is stale where the commit is stale")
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
            )
                .Of("PostTagging", "Keeps the tag")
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
            )
                .Of("PostDeletion", "Is stale")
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
                                var branch = new StaleBranches(memory);
                                using var picture = new Pictured("Is stale");
                                Assert.True(
                                    (await new PostTagging(wish, branch).Yield()).IsT3
                                );
                            }
                        }
                        """
                    )
                ]
            )
                .Stretch("PostTagging", "Is stale")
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
            )
                .Stretch("Approval", "Fails")
        );

    [Fact]
    public void HasNoTestForATitleNoTestPictures() =>
        Assert.Empty(
            new TestSources(
                [
                    CSharpSyntaxTree.ParseText(TESTS)
                ]
            )
                .Of("PostTagging", "Keeps the tag")
        );
}
