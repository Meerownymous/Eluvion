using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Scalar;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Doc of a declaration under the given head, or an empty doc if no part has a summary.</summary>
public sealed class DeclarationDoc(IEnumerable<SyntaxNode> parts, IText head) : ScalarEnvelope<Doc>(() =>
    parts.SelectMany(part => new SummaryWords(part))
        .AsMapped(words => new Doc(head.Str(), words.Str()))
        .FirstOrDefault(new Doc())
)
{
    /// <summary>Doc of a class under its name and parameters, or an empty doc if no part has a summary.</summary>
    public DeclarationDoc(IReadOnlyList<TypeDeclarationSyntax> parts) : this(
        parts,
        new AsText(() => $"{parts[0].Identifier}{parts[0].TypeParameterList}{ParametersAsWritten(parts)}")
    )
    { }

    private static string ParametersAsWritten(IEnumerable<TypeDeclarationSyntax> parts) =>
        new Joined(
            "",
            parts.SelectMany(part => part.ChildNodes())
                .OfType<ParameterListSyntax>()
                .AsMapped(parameters => new UnindentedCode(parameters))
        ).Str();
}
