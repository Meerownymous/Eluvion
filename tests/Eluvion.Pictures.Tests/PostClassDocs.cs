using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>Docs of the classes around a post, one of which has no doc.</summary>
public sealed class PostClassDocs() : SeedEnvelope<IMap<string, Doc>>(
    new AsSeed<IMap<string, Doc>>(() =>
        new ClassDocs(
            new SourceCompilation(
                "App",
                new ParsedSources([SOURCES])
            ).Value()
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
