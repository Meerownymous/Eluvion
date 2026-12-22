using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The class that the given parts declare: its documented part with the parameters, bases and members of every part.</summary>
public sealed class WholeClass(IEnumerable<TypeDeclarationSyntax> parts) : ScalarEnvelope<TypeDeclarationSyntax>(() =>
    Whole(
        parts.OrderByDescending(part =>
            new SummaryWords(part)
                .Any()
        ).ToList()
    )
)
{
    private static TypeDeclarationSyntax Whole(IReadOnlyList<TypeDeclarationSyntax> parts) =>
        parts.Count == 1
            ? parts[0]
            : InPlace(
                parts[0],
                Extended(
                    parts[0],
                    parts.Skip(1)
                        .ToList()
                )
            );

    // the part with the first parameter list of all, and with the bases and members of the others behind its own
    private static BaseTypeDeclarationSyntax Extended(TypeDeclarationSyntax part, IReadOnlyList<TypeDeclarationSyntax> others) =>
        others.Prepend(part)
            .SelectMany(each =>
                each.ChildNodes()
                    .OfType<ParameterListSyntax>()
            ).Take(1)
            .Aggregate(part, (whole, parameters) => whole.WithParameterList(parameters))
            .AddMembers(
                others.SelectMany(other => other.Members)
                    .ToArray()
            ).AddBaseListTypes(
                others.SelectMany(other => new ClassBases(other))
                    .ToArray()
            );

    // the whole class where its part stands, so its namespace and the classes around it stay around it
    private static TypeDeclarationSyntax InPlace(TypeDeclarationSyntax part, BaseTypeDeclarationSyntax whole)
    {
        var mark = new SyntaxAnnotation();
        return part.SyntaxTree.GetRoot()
            .ReplaceNode(
                part,
                whole.WithAdditionalAnnotations(mark)
            ).GetAnnotatedNodes(mark)
            .OfType<TypeDeclarationSyntax>()
            .First();
    }
}
