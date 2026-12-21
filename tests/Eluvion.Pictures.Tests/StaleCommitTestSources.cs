using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The sources of the tests that picture the given use case under a title, among two tests of a stale commit.</summary>
public sealed class StaleCommitTestSources(string useCase, string title) : SeedEnvelope<IEnumerable<string>>(
    new AsSeed<IEnumerable<string>>(() =>
        new TestSources(
            [
                CSharpSyntaxTree.ParseText(TESTS)
            ]
        ).Of(useCase, title)
    )
)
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
}
