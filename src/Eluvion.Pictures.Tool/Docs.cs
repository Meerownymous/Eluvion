using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The doc comment and the head of the declaration of every class and record in the given sources,
/// by name; where two share a name, the first one counts.
/// </summary>
public sealed class Docs(IEnumerable<SyntaxTree> trees)
{
    private readonly Lazy<Dictionary<string, Doc>> described = new(() => Described(trees));

    /// <summary>The doc of the class with the given name; none where it has none.</summary>
    public IEnumerable<Doc> Of(string name) =>
        described.Value.TryGetValue(name, out var doc) ? [doc] : [];

    /// <summary>The words of the doc of the class with the given name; an empty text where it has none.</summary>
    public string Text(string name) =>
        Of(name)
            .Select(doc => doc.Txt)
            .FirstOrDefault("");

    private static Dictionary<string, Doc> Described(IEnumerable<SyntaxTree> trees)
    {
        var nodes = trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        )
            .ToList();
        return nodes.OfType<TypeDeclarationSyntax>()
            .SelectMany(type =>
                Doc(
                    type,
                    Head(type)
                )
                    .Select(doc => (Name: type.Identifier.Text, Doc: doc))
            )
            // the smart that makes a seed of a value stands for the seed it makes
            .Concat(
                nodes.OfType<MethodDeclarationSyntax>()
                    .Where(method => method.Identifier.Text == "AsSeed" && method.ParameterList.Parameters.Count == 1)
                    .SelectMany(method =>
                        Doc(
                            method,
                            $"{method.Identifier}{method.TypeParameterList}{Laid(method.ParameterList)}"
                        )
                            .Select(doc => (Name: ".AsSeed()", Doc: doc))
                    )
            )
            .GroupBy(described => described.Name)
            .ToDictionary(
                group => group.Key,
                group =>
                    group.First()
                        .Doc
            );
    }

    private static string Head(TypeDeclarationSyntax type) =>
        $"{type.Identifier}{type.TypeParameterList}{string.Concat(type.ChildNodes().OfType<ParameterListSyntax>().Select(Laid))}";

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

    /// <summary>The code of the given node as its source lays it out: each line under the first moved left by the indentation of the line the code begins on.</summary>
    public static string Laid(SyntaxNode node) => Laid(node, node.GetFirstToken());

    /// <summary>The code of the given node from the given token on, laid out as <see cref="Laid(SyntaxNode)"/> lays it out.</summary>
    public static string Laid(SyntaxNode node, SyntaxToken from)
    {
        var text = node.SyntaxTree.GetText();
        var line = text.Lines
            .GetLineFromPosition(from.SpanStart)
            .ToString();
        var indent = line.Length - line.TrimStart().Length;
        return string.Join(
            "\n",
            text.ToString(
                TextSpan.FromBounds(from.SpanStart, node.Span.End)
            )
                .Replace("\r\n", "\n")
                .Split('\n')
                .Select((each, at) => at == 0 ? each : each[Math.Min(indent, each.Length - each.TrimStart().Length)..])
        );
    }

    /// <summary>The given text on one line, every run of white space one blank.</summary>
    public static string Flat(string text) =>
        Regex.Replace(
            Regex.Replace(text, @"\s+", " "),
            @"\( ",
            "("
        )
            .Trim();
}
