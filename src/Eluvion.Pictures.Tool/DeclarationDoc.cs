using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Scalar;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of what the given parts declare, under its head; an empty doc where no part has a summary.</summary>
public sealed class DeclarationDoc(IEnumerable<SyntaxNode> parts, IText head) : ScalarEnvelope<Doc>(() =>
    parts.SelectMany(part => new SummaryWords(part))
        .AsMapped(words => new Doc(head.Str(), words.Str()))
        .FirstOrDefault(
            new Doc()
        )
)
{
    /// <summary>The doc of the class of the given parts under its name and its parameters; an empty doc where no part has a summary.</summary>
    public DeclarationDoc(IReadOnlyList<TypeDeclarationSyntax> parts) : this(
        parts,
        new AsText(() => $"{parts[0].Identifier}{parts[0].TypeParameterList}{Laid(parts)}")
    )
    { }

    // the parameters of the class as its source lays them out
    private static string Laid(IEnumerable<TypeDeclarationSyntax> parts) =>
        new Joined(
            "",
            parts.SelectMany(part => part.ChildNodes())
                .OfType<ParameterListSyntax>()
                .AsMapped(parameters => new UnindentedCode(parameters))
        ).Str();
}
