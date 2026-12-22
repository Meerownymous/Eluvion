using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The doc of every class and record in the given sources, by name, and an empty doc for a name that has none.</summary>
public sealed class ClassDocMap(IEnumerable<SyntaxTree> trees) : MapEnvelope<string, Doc>(
    new BackFalling<string, Doc>(
        new AsMap<string, Doc>(() =>
            // the map keeps the last doc of a name, and the first one counts
            Documented(trees)
                .DistinctBy(doc => doc.Key())
        ),
        _ => new Doc()
    )
)
{
    // the docs of the declarations that carry one, in the order of the sources
    private static IEnumerable<IPair<string, Doc>> Documented(IEnumerable<SyntaxTree> trees)
    {
        var nodes = trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ).ToList();
        return nodes.OfType<TypeDeclarationSyntax>()
            .SelectMany(declaration => Documented(declaration.Identifier.Text, declaration, () => Head(declaration)))
            // the smart that makes a seed of a value stands for the seed it makes
            .Concat(
                nodes.OfType<MethodDeclarationSyntax>()
                    .Where(method => method.Identifier.Text == "AsSeed" && method.ParameterList.Parameters.Count == 1)
                    .SelectMany(method =>
                        Documented(".AsSeed()", method, () => $"{method.Identifier}{method.TypeParameterList}{new LaidText(method.ParameterList).Str()}")
                    )
            );
    }

    // the doc of the declaration under the given name, read when it is asked for; none where it has no summary
    private static IEnumerable<IPair<string, Doc>> Documented(string name, SyntaxNode declaration, Func<string> head) =>
        new SummaryWords(declaration)
            .Select(words =>
                new AsPair<string, Doc>(
                    name,
                    () => new Doc(head(), words.Str())
                )
            );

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
}
