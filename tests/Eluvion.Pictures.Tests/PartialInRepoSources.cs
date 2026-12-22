using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The sources of a posting and of its InRepo in two parts, one with its doc and one with its parameters and its envelope.</summary>
public sealed class PartialInRepoSources() : EnumerableEnvelope<SyntaxTree>(
    new ParsedSources([IN_REPO])
)
{
    private const string IN_REPO = """
        /// <summary>The post kept in the repo.</summary>
        public sealed partial class InRepo;
        public sealed partial class InRepo(Store repo) : EffectEnvelope<Post>(_ => { });
        public sealed class Posting(Post post, Store repo) : UseCaseEnvelope<Post>(post.AsSeed().Effect(new InRepo(repo)));
        """;
}
