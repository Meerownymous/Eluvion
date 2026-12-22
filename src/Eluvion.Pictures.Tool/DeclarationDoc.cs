using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Scalar;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of the given declaration under its head; an empty doc where it has no summary.</summary>
public sealed class DeclarationDoc(SyntaxNode declaration, IText head) : ScalarEnvelope<Doc>(() =>
    new SummaryWords(declaration)
        .AsMapped(words => new Doc(head.Str(), words.Str()))
        .FirstOrDefault(
            new Doc()
        )
)
{
    /// <summary>The doc of the given class or record under its name and its parameters; an empty doc where it has no summary.</summary>
    public DeclarationDoc(TypeDeclarationSyntax declared) : this(
        declared,
        new AsText(() => $"{declared.Identifier}{declared.TypeParameterList}{Laid(declared)}")
    )
    { }

    // the parameters of the declaration as its source lays them out
    private static string Laid(TypeDeclarationSyntax declared) =>
        new Joined(
            "",
            declared.ChildNodes()
                .OfType<ParameterListSyntax>()
                .AsMapped(parameters => new UnindentedCode(parameters))
        ).Str();
}
