using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The tests among the given sources that picture a use case, by the run each pictures, with the lines of its picture.</summary>
public sealed class PicturingTestMap(IEnumerable<SyntaxTree> trees) : MapEnvelope<TitledRun, PicturingTest>(
    new AsMap<TitledRun, PicturingTest>(() =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ).SelectMany(node =>
            Picturing(node)
                .SelectMany(picturing =>
                    node.AncestorsAndSelf()
                        .OfType<MethodDeclarationSyntax>()
                        .Take(1)
                        .Select(test =>
                            new AsPair<TitledRun, PicturingTest>(
                                picturing,
                                () => Read(node, test)
                            )
                        )
                )
            // the map keeps the last test of a run, and the first one counts
        ).DistinctBy(test => test.Key())
    )
)
{
    private static PicturingTest Read(SyntaxNode node, MethodDeclarationSyntax test)
    {
        var (first, last) = Pictured(node);
        int Line(FileLinePositionSpan span, bool end) =>
            (end ? span.EndLinePosition : span.StartLinePosition).Line
            - test.GetLocation()
                .GetLineSpan()
                .StartLinePosition.Line;
        return new PicturingTest(
            Unindented(test),
            (
                Line(
                    first.GetLocation()
                        .GetLineSpan(),
                    false
                ),
                Line(
                    last.GetLocation()
                        .GetLineSpan(),
                    true
                )
            )
        );
    }

    // the use case and the title the given node pictures, where it pictures one
    private static IEnumerable<TitledRun> Picturing(SyntaxNode node) =>
        // new TimelinePosting(…).Pictured("Keeps the moment of posting")
        new[] { node }
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call => new MemberCalls(call))
            .Where(call => call.Name == "Pictured")
            .SelectMany(call =>
                Named(call.On)
                    .SelectMany(useCase =>
                        Titled(call.Call.ArgumentList)
                            .Select(title => new TitledRun(useCase, title))
                    )
            );

    // the statement that pictures, or the expression of a test that is one
    private static (SyntaxNode First, SyntaxNode Last) Pictured(SyntaxNode picture) =>
        picture.AncestorsAndSelf()
            .OfType<StatementSyntax>()
            .Take(1)
            .Select<StatementSyntax, (SyntaxNode First, SyntaxNode Last)>(statement => (statement, statement))
            .DefaultIfEmpty(
                picture.AncestorsAndSelf()
                    .OfType<ArrowExpressionClauseSyntax>()
                    .Select<ArrowExpressionClauseSyntax, (SyntaxNode First, SyntaxNode Last)>(arrow => (arrow, arrow))
                    .DefaultIfEmpty((picture, picture))
                    .First()
            ).First();

    // the use case the given expression makes in place, where it makes one
    private static IEnumerable<string> Named(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClassAnswer()
                    .Of(made)
            );

    private static IEnumerable<string> Titled(ArgumentListSyntax arguments) =>
        arguments.Arguments
            .Take(1)
            .SelectMany(argument =>
                argument.ChildNodes()
                    .OfType<LiteralExpressionSyntax>()
            ).Where(literal => literal.IsKind(SyntaxKind.StringLiteralExpression))
            .Select(literal => literal.Token.ValueText);

    // the test as it stands in its file, its attributes included, moved to the left edge
    private static string Unindented(MethodDeclarationSyntax test) =>
        new OutdentedText(
            new AsText(() =>
                test.GetLeadingTrivia()
                    .LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia))
                    .ToString() + test.WithoutLeadingTrivia()
                        .WithoutTrailingTrivia()
                        .ToString()
            )
        ).Str();
}

/// <summary>A run of a use case that a test pictures, by the name of the use case and the title of the picture.</summary>
public sealed record TitledRun(string UseCase, string Title);

/// <summary>The test that pictures a run: its source, and the first and the last line of the picture, counted from 0.</summary>
public sealed record PicturingTest(string Source, (int From, int To) Lines);
