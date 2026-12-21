using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The words of a part of a doc comment: a text as it stands, an element as the words of what it holds on one line, and
/// a reference as the last part of the name it refers to. Anything else has no words.
/// </summary>
public sealed class DocWords : NodeAnswer<string>
{
    public override string VisitXmlText(XmlTextSyntax node) =>
        string.Concat(
            node.TextTokens.Select(token => token.Text)
        );

    public override string VisitXmlElement(XmlElementSyntax node) =>
        Flat(
            string.Concat(
                node.Content.Select(Of)
            )
        );

    public override string VisitXmlEmptyElement(XmlEmptyElementSyntax node) =>
        node.Attributes.Select(Of)
            .FirstOrDefault(text => text.Length > 0, "");

    public override string VisitXmlCrefAttribute(XmlCrefAttributeSyntax node) =>
        node.Cref.ToString()
            .Split('.')[^1];

    public override string VisitXmlNameAttribute(XmlNameAttributeSyntax node) => node.Identifier.ToString();

    public override string DefaultVisit(SyntaxNode node) => "";

    // the text on one line, every run of white space one blank
    private static string Flat(string text) =>
        Regex.Replace(
            Regex.Replace(text, @"\s+", " "),
            @"\( ",
            "("
        ).Trim();
}
