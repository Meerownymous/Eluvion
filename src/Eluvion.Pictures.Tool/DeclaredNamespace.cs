using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Full namespace that the node is declared in, or an empty text if it is in none.</summary>
public sealed class DeclaredNamespace(SyntaxNode node) : TextEnvelope(
    new Joined(
        ".",
        node.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .AsReversed()
            .AsMapped(space => $"{space.Name}")
    )
);
