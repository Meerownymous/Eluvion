using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>Sources of a posting and its InRepo, split into one part with the doc and one with the parameters and the envelope.</summary>
public sealed class PartialClassSources() : EnumerableEnvelope<SyntaxTree>(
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
