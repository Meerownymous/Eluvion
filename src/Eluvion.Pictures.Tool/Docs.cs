using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The doc comment and the head of the declaration of every class and record in the given sources,
/// by name; where two share a name, the first one counts.
/// </summary>
public sealed class Docs(IEnumerable<SyntaxTree> trees) : IClassDocs
{
    private readonly Lazy<Dictionary<string, Doc>> described = new(() => Described(trees));

    public IEnumerable<Doc> Of(string name) =>
        described.Value.TryGetValue(name, out var doc) ? [doc] : [];

    public string Text(string name) =>
        Of(name)
            .Select(doc => doc.Txt)
            .FirstOrDefault("");

    private static Dictionary<string, Doc> Described(IEnumerable<SyntaxTree> trees)
    {
        var nodes = trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ).ToList();
        return nodes.OfType<TypeDeclarationSyntax>()
            .SelectMany(declared =>
                Doc(
                    declared,
                    Head(declared)
                ).Select(doc => (Name: declared.Identifier.Text, Doc: doc))
            )
            // the smart that makes a seed of a value stands for the seed it makes
            .Concat(
                nodes.OfType<MethodDeclarationSyntax>()
                    .Where(method => method.Identifier.Text == "AsSeed" && method.ParameterList.Parameters.Count == 1)
                    .SelectMany(method =>
                        Doc(
                            method,
                            $"{method.Identifier}{method.TypeParameterList}{new LaidText(method.ParameterList).Text()}"
                        ).Select(doc => (Name: ".AsSeed()", Doc: doc))
                    )
            ).GroupBy(described => described.Name)
            .ToDictionary(
                group => group.Key,
                group =>
                    group.First()
                        .Doc
            );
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

    private static IEnumerable<Doc> Doc(SyntaxNode node, string head) =>
        Summary(node)
            .Select(text => new Doc(head, text));

    /// <summary>The words of the summary the given node is documented with; none where it has no summary.</summary>
    public static IEnumerable<string> Summary(SyntaxNode node) =>
        node.GetLeadingTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .SelectMany(comment => comment.Content.OfType<XmlElementSyntax>())
            .Where(element => element.StartTag.Name.ToString() == "summary")
            .Take(1)
            .Select(summary =>
                new DocWords()
                    .Of(summary)
            );
}
