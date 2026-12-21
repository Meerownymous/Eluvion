using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The words of the summary the given node is documented with; none where it has no summary.</summary>
public sealed class SummaryWords(SyntaxNode node) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        node.GetLeadingTrivia()
            .Select(trivia => trivia.GetStructure())
            .OfType<DocumentationCommentTriviaSyntax>()
            .SelectMany(comment => comment.Content.OfType<XmlElementSyntax>())
            .Where(element => element.StartTag.Name.ToString() == "summary")
            .Take(1)
            .Select(summary =>
                new DocWordsAnswer()
                    .Of(summary)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
