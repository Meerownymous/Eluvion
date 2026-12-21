using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The classes and records declared in the given sources, by name, several of one name kept in the order of the sources.</summary>
public sealed class SourceDeclarations(IEnumerable<SyntaxTree> trees) : ILookup<string, TypeDeclarationSyntax>
{
    private readonly Lazy<ILookup<string, TypeDeclarationSyntax>> declared = new(() =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<TypeDeclarationSyntax>()
        ).ToLookup(declaration => declaration.Identifier.Text)
    );

    public IEnumerable<TypeDeclarationSyntax> this[string key] =>
        declared.Value[key];

    public int Count =>
        declared.Value.Count;

    public bool Contains(string key) =>
        declared.Value.Contains(key);

    public IEnumerator<IGrouping<string, TypeDeclarationSyntax>> GetEnumerator() =>
        declared.Value.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
