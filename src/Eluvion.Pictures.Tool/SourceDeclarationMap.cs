using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The classes and records declared in the given sources, by name, several of one name kept in the order of the sources.</summary>
public sealed class SourceDeclarationMap(IEnumerable<SyntaxTree> trees) : MapEnvelope<string, IEnumerable<TypeDeclarationSyntax>>(
    new BackFalling<string, IEnumerable<TypeDeclarationSyntax>>(
        new AsMap<string, IEnumerable<TypeDeclarationSyntax>>(() =>
            new SourceNodes<TypeDeclarationSyntax>(trees)
                .GroupBy(declared => declared.Identifier.Text)
                .AsMapped(named => new AsPair<string, IEnumerable<TypeDeclarationSyntax>>(named.Key, named))
        ),
        _ => []
    )
);
