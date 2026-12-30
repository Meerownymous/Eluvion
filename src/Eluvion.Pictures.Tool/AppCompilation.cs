using Microsoft.CodeAnalysis;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>Compilation of an app with Eluvion and the app's steps, where the global usings of each only apply to its own sources.</summary>
public sealed class AppCompilation(IEnumerable<SyntaxTree> app, IEnumerable<SyntaxTree> steps, Compilation eluvion) : ScalarEnvelope<Compilation>(() =>
    new SourceCompilation(
        "App",
        app,
        new SourceCompilation("Steps", steps, eluvion)
            .Value(),
        eluvion
    ).Value()
);
