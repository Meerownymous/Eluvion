using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The doc comment and the head of the declaration of every class and record in the given sources,
/// by name; where two share a name, the first one counts.
/// </summary>
public sealed class Docs(IEnumerable<SyntaxTree> trees)
{
    private readonly Lazy<Dictionary<string, JsonObject>> described = new(() => Described(trees));

    /// <summary>The doc of the class with the given name, as sig and txt; an empty object where it has none.</summary>
    public JsonObject Of(string name) =>
        described.Value.TryGetValue(name, out var doc) ? (JsonObject)doc.DeepClone() : new JsonObject();

    private static Dictionary<string, JsonObject> Described(IEnumerable<SyntaxTree> trees)
    {
        var docs = new Dictionary<string, JsonObject>();
        foreach (var node in trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ))
        {
            var (name, doc) = node switch
            {
                TypeDeclarationSyntax type => (type.Identifier.Text, Doc(
                    type,
                    Head(type)
                )),
                // the smart that makes a seed of a value stands for the seed it makes
                MethodDeclarationSyntax { Identifier.Text: "AsSeed" } method when method.ParameterList.Parameters.Count == 1
                    => (".AsSeed()", Doc(
                        method,
                        $"{method.Identifier}{method.TypeParameterList}{Laid(method.ParameterList)}"
                    )),
                _ => ("", default(JsonObject))
            };
            if (doc is not null && !docs.ContainsKey(name)) docs[name] = doc;
        }
        return docs;
    }

    private static string Head(TypeDeclarationSyntax type) =>
        $"{type.Identifier}{type.TypeParameterList}{(type.ParameterList is { } parameters ? Laid(parameters) : "")}";

    private static JsonObject? Doc(SyntaxNode node, string head) =>
        Summary(node) is { } text ? new JsonObject { ["sig"] = head, ["txt"] = text } : null;

    /// <summary>The words of the summary the given node is documented with; none where it has no summary.</summary>
    public static string? Summary(SyntaxNode node)
    {
        var summary = node.GetLeadingTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .SelectMany(comment => comment.Content.OfType<XmlElementSyntax>())
            .FirstOrDefault(element => element.StartTag.Name.ToString() == "summary");
        return summary is null ? null : Text(summary.Content);
    }

    // the words of a summary, a reference standing for the last part of its name
    private static string Text(SyntaxList<XmlNodeSyntax> content) =>
        Flat(
            string.Concat(
                content.Select(part =>
                    part switch
                    {
                        XmlTextSyntax text => string.Concat(
                            text.TextTokens.Select(token => token.Text)
                        ),
                        XmlEmptyElementSyntax reference => Referenced(reference),
                        XmlElementSyntax inner => Text(inner.Content),
                        _ => ""
                    }
                )
            )
        );

    private static string Referenced(XmlEmptyElementSyntax reference) =>
        reference.Attributes.Select(attribute => attribute switch
        {
            XmlCrefAttributeSyntax cref => cref.Cref.ToString()
                .Split('.')[^1],
            XmlNameAttributeSyntax name => name.Identifier.ToString(),
            _ => ""
        })
            .FirstOrDefault(text => text.Length > 0, "");

    /// <summary>
    /// The code of the given node as its source lays it out, or of the stretch from its first token on where one is
    /// given: each line under the first moved left by the indentation of the line the code begins on.
    /// </summary>
    public static string Laid(SyntaxNode node, SyntaxToken? from = null)
    {
        var text = node.SyntaxTree.GetText();
        var start = (from ?? node.GetFirstToken()).SpanStart;
        var line = text.Lines
            .GetLineFromPosition(start)
            .ToString();
        var indent = line.Length - line.TrimStart().Length;
        return string.Join(
            "\n",
            text.ToString(
                TextSpan.FromBounds(start, node.Span.End)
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
