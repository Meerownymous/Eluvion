using Microsoft.CodeAnalysis;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The compilation of the sources of Eluvion itself against the libraries that this process runs on, made once.</summary>
public sealed class EluvionCompilation() : ScalarEnvelope<Compilation>(
    new Sticky<Compilation>(
        new SourceCompilation(
            "Eluvion",
            new ParsedSources(),
            new RuntimeLibraries()
        )
    )
);
