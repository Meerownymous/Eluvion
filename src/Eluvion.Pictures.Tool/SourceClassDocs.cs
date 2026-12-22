using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of every class and record in the given sources, by name, the first documented one of each name counting.</summary>
public sealed class SourceClassDocs : ReadOnlyDictionaryEnvelope<string, Doc>
{
    private sealed record Declaration(string Name, SyntaxNode Node, Func<string> Head);

    /// <summary>The doc of every class and record in the given sources, by name.</summary>
    public SourceClassDocs(IEnumerable<SyntaxTree> trees) : this(new Lazy<ILookup<string, Declaration>>(() => Declared(trees)))
    { }

    // the docs of the declarations by the name each may carry a doc of; a doc is read when its name is asked
    private SourceClassDocs(Lazy<ILookup<string, Declaration>> declared) : base(
        () =>
            declared.Value
                .Where(named =>
                    Docs(named)
                        .Any()
                ).Select(named => named.Key),
        name => Docs(declared.Value[name])
    )
    { }

    // the declarations that may carry the doc of a name, in the order of the sources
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
                        new Declaration(".AsSeed()", method, () => $"{method.Identifier}{method.TypeParameterList}{new LaidText(method.ParameterList).Str()}")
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
                    .Str()
            );

    private static IEnumerable<Doc> Docs(IEnumerable<Declaration> declared) =>
        declared.SelectMany(each =>
            new SummaryWords(each.Node)
                .Select(text => new Doc(each.Head(), text))
        );
}
