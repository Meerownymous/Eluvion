using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>Compilation of the sources with some libraries, where the sources win if both declare the same class.</summary>
public sealed class SourceCompilation(string name, IEnumerable<SyntaxTree> sources, IEnumerable<MetadataReference> libraries) : ScalarEnvelope<Compilation>(() =>
    CSharpCompilation.Create(
        name,
        sources,
        libraries,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
    )
)
{
    /// <summary>Compilation of the sources with some libraries and everything those libraries are compiled with.</summary>
    public SourceCompilation(string name, IEnumerable<SyntaxTree> sources, params Compilation[] libraries) : this(
        name,
        sources,
        libraries.AsMapped(library => library.ToMetadataReference())
            .Concat(
                libraries.SelectMany(library => library.References)
            ).AsDistinct()
    )
    { }
}
