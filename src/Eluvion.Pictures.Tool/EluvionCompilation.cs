using Microsoft.CodeAnalysis;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>Compilation of Eluvion's own sources with the libraries this process runs on, made only once.</summary>
public sealed class EluvionCompilation() : ScalarEnvelope<Compilation>(
    new Sticky<Compilation>(
        new SourceCompilation(
            "Eluvion",
            new ParsedSources(),
            new RuntimeLibraries()
        )
    )
);
