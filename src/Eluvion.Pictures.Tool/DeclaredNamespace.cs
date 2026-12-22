using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The whole namespace the given node is declared in; an empty text outside of every namespace.</summary>
public sealed class DeclaredNamespace(SyntaxNode node) : TextEnvelope(
    new Joined(
        ".",
        node.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .AsReversed()
            .AsMapped(space => $"{space.Name}")
    )
);
