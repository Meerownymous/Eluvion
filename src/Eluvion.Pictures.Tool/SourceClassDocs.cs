using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of every class and record in the given sources, by name, the first documented one of each name counting.</summary>
public sealed class SourceClassDocs(IEnumerable<SyntaxTree> trees) : IReadOnlyDictionary<string, Doc>
{
    private sealed record Declaration(string Name, SyntaxNode Node, Func<string> Head);

    // every declaration that may carry the doc of a name, in the order of the sources; a doc is read when its name is asked
    private readonly Lazy<ILookup<string, Declaration>> declared = new(() => Declared(trees));

    public Doc this[string key] =>
        TryGetValue(key, out var doc) ? doc : throw new KeyNotFoundException(key);

    public IEnumerable<string> Keys =>
        declared.Value
            .Select(group => group.Key)
            .Where(ContainsKey);

    public IEnumerable<Doc> Values =>
        Keys.Select(key => this[key]);

    public int Count =>
        Keys.Count();

    public bool ContainsKey(string key) =>
        Found(key)
            .Any();

    public bool TryGetValue(string key, out Doc value)
    {
        var found = Found(key)
            .ToList();
        value = found.FirstOrDefault(new Doc());
        return found.Count > 0;
    }

    public IEnumerator<KeyValuePair<string, Doc>> GetEnumerator() =>
        Keys.Select(key => new KeyValuePair<string, Doc>(key, this[key]))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // the doc of the first declaration of the name that has one
    private IEnumerable<Doc> Found(string name) =>
        declared.Value[name]
            .SelectMany(each => Doc(each.Node, each.Head))
            .Take(1);

    private static ILookup<string, Declaration> Declared(IEnumerable<SyntaxTree> trees)
    {
        var nodes = trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ).ToList();
        return nodes.OfType<TypeDeclarationSyntax>()
            .Select(declaration => new Declaration(declaration.Identifier.Text, declaration, () => Head(declaration)))
            // the smart that makes a seed of a value stands for the seed it makes
            .Concat(
                nodes.OfType<MethodDeclarationSyntax>()
                    .Where(method => method.Identifier.Text == "AsSeed" && method.ParameterList.Parameters.Count == 1)
                    .Select(method =>
                        new Declaration(
                            ".AsSeed()",
                            method,
                            () => $"{method.Identifier}{method.TypeParameterList}{new LaidText(method.ParameterList).Text()}"
                        )
                    )
            ).ToLookup(each => each.Name);
    }

    private static string Head(TypeDeclarationSyntax declared) =>
        $"{declared.Identifier}{declared.TypeParameterList}{string.Concat(Laid(declared))}";

    // the parameter lists of the declaration as its source lays them out
    private static IEnumerable<string> Laid(TypeDeclarationSyntax declared) =>
        declared.ChildNodes()
            .OfType<ParameterListSyntax>()
            .Select(parameters =>
                new LaidText(parameters)
                    .Text()
            );

    private static IEnumerable<Doc> Doc(SyntaxNode node, Func<string> head) =>
        new SummaryWords(node)
            .Select(text => new Doc(head(), text));
}
