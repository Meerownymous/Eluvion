using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The namespace the given node is declared in; an empty text outside of every namespace.</summary>
public sealed class NamespaceText(SyntaxNode node) : IText
{
    public string Text() =>
        node.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .Select(space => space.Name.ToString())
            .FirstOrDefault("");
}
