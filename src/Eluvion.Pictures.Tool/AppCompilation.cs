using Microsoft.CodeAnalysis;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The compilation of an app against Eluvion and the steps it makes, the usings of each reaching its own sources alone.</summary>
public sealed class AppCompilation(IEnumerable<SyntaxTree> app, IEnumerable<SyntaxTree> steps, Compilation eluvion) : ScalarEnvelope<Compilation>(() =>
    new SourceCompilation(
        "App",
        app,
        new SourceCompilation("Steps", steps, eluvion)
            .Value(),
        eluvion
    ).Value()
);
