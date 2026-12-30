using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Words of the node's summary, or none if it has no summary.</summary>
public sealed class SummaryWords(SyntaxNode node) : EnumerableEnvelope<IText>(() =>
    node.GetLeadingTrivia()
        .Select(trivia => trivia.GetStructure())
        .OfType<DocumentationCommentTriviaSyntax>()
        .SelectMany(comment => comment.Content.OfType<XmlElementSyntax>())
        .Where(element => element.StartTag.Name.ToString() == "summary")
        .Take(1)
        .Select(summary =>
            new AsText(() =>
                new DocWordsAnswer()
                    .Of(summary)
            )
        )
);
