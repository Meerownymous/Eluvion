using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The compilation of the given sources against some libraries, whose classes stand behind those of the sources.</summary>
public sealed class SourceCompilation(string name, IEnumerable<SyntaxTree> sources, params Compilation[] libraries) : ScalarEnvelope<Compilation>(() =>
    CSharpCompilation.Create(
        name,
        sources,
        libraries.AsMapped(library => library.ToMetadataReference())
    )
);
