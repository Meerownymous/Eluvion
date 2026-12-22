using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The classes and records declared in the given sources, by name, several of one name kept in the order of the sources.</summary>
public sealed class SourceDeclarations(IEnumerable<SyntaxTree> trees) : MapEnvelope<string, IEnumerable<TypeDeclarationSyntax>>(
    new BackFalling<string, IEnumerable<TypeDeclarationSyntax>>(
        new AsMap<string, IEnumerable<TypeDeclarationSyntax>>(() =>
            new SourceNodes<TypeDeclarationSyntax>(trees)
                // LINQ's GroupBy, for the Grouped of Tonga hands every key all values
                .GroupBy(declared => declared.Identifier.Text)
                .AsMapped(named =>
                    new AsPair<string, IEnumerable<TypeDeclarationSyntax>>(
                        named.Key,
                        Classes(named)
                    )
                )
        ),
        _ => []
    )
)
{
    // the classes of one name, each with all of its parts
    private static IEnumerable<TypeDeclarationSyntax> Classes(IEnumerable<TypeDeclarationSyntax> named) =>
        named.GroupBy(declared =>
            (
                new QualifiedClassName(declared)
                    .Str(),
                declared.Arity
            )
        ).AsMapped(parts =>
            new WholeClass(parts)
                .Value()
        ).AsSticky();
}
