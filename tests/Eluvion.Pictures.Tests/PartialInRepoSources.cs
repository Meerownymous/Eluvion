using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The sources of an InRepo in two parts, one with its parameters and its envelope and one with its doc.</summary>
public sealed class PartialInRepoSources() : EnumerableEnvelope<SyntaxTree>(
    new ParsedSources([IN_REPO])
)
{
    private const string IN_REPO = """
        public sealed partial class InRepo(Store repo) : EffectEnvelope<Post>(_ => { });
        /// <summary>The post kept in the repo.</summary>
        public sealed partial class InRepo;
        """;
}
