using Eluvion.Pictures.Tool;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The sources of a post deletion and a post tagging, each with a Wish of its own.</summary>
public sealed class WishSources() : EnumerableEnvelope<SyntaxTree>(
    new ParsedSources([DELETION, TAGGING])
)
{
    private const string DELETION = """
        namespace App.Deletion;
        public sealed class PostDeletion
        {
            public sealed record Wish(Guid PostId);
        }
        """;

    private const string TAGGING = """
        namespace App.Tagging;
        public sealed class PostTagging
        {
            public sealed record Wish(string Label);
        }
        """;
}
