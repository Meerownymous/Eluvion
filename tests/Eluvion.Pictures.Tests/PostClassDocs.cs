using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis.CSharp;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>The docs of the classes of a post, one of them without a doc.</summary>
public sealed class PostClassDocs() : SeedEnvelope<IMap<string, Doc>>(
    new AsSeed<IMap<string, Doc>>(() =>
        new ClassDocMap(
            [
                CSharpSyntaxTree.ParseText(SOURCES)
            ]
        )
    )
)
{
    private const string SOURCES = """
        /// <summary>A post written from an authored command.</summary>
        public sealed class WrittenPost(string text);

        public sealed class Undocumented;

        /// <summary>The tag of a post.</summary>
        public sealed record Tag(string Name);
        """;
}
