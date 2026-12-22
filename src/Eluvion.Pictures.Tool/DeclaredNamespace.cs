using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The namespace the given node is declared in; an empty text outside of every namespace.</summary>
public sealed class DeclaredNamespace(SyntaxNode node) : TextEnvelope(() =>
    node.Ancestors()
        .OfType<BaseNamespaceDeclarationSyntax>()
        .Select(space => space.Name.ToString())
        .FirstOrDefault("")
);
