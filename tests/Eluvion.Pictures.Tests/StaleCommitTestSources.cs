using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tests;

/// <summary>The tests of two use cases that picture a stale commit under one title, by the run each pictures.</summary>
public sealed class StaleCommitTestSources() : SeedEnvelope<IReadOnlyDictionary<TitledRun, PicturingTest>>(
    new AsSeed<IReadOnlyDictionary<TitledRun, PicturingTest>>(() =>
        new TestSources(
            [
                CSharpSyntaxTree.ParseText(TESTS)
            ]
        )
    )
)
{
    private const string TESTS = """
        public sealed class PostTaggingTests
        {
            [Fact]
            public async Task IsStaleWhereTheCommitIsStale()
                => Assert.True((await new PostTagging(branch).Pictured("Is stale where the commit is stale").Yield(new(ownerId, postId, "trip"))).IsT3);
        }

        public sealed class PostDeletionTests
        {
            [Fact]
            public async Task IsStaleWhereTheCommitIsStale()
            {
                var memory = new StandInMemory();
                Assert.True((await new PostDeletion(branch).Pictured("Is stale where the commit is stale").Yield(new(ownerId, postId))).IsT2);
            }
        }
        """;
}
