using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The compilation of the given sources against some libraries, whose classes stand behind those of the sources.</summary>
public sealed class SourceCompilation(string name, IEnumerable<SyntaxTree> sources, IEnumerable<MetadataReference> libraries) : ScalarEnvelope<Compilation>(() =>
    CSharpCompilation.Create(
        name,
        sources,
        libraries,
        // a value that may be missing keeps its question mark
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
    )
)
{
    /// <summary>The compilation of the given sources against some libraries and all that these are compiled against.</summary>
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
