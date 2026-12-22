using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The tests among the given sources that picture a use case, by the run each pictures, with the lines of its picture.</summary>
public sealed class PicturingTests(IEnumerable<SyntaxTree> trees) : MapEnvelope<TitledRun, PicturingTest>(
    new FirstPairMap<TitledRun, PicturingTest>(() =>
        // new TimelinePosting(…).Pictured("Keeps the moment of posting")
        new MemberCalls(
            new SourceNodes<SyntaxNode>(trees)
        ).AsFiltered(call => call.Name == "Pictured")
            .SelectMany(call =>
                Pictures(call)
                    .SelectMany(picturing =>
                        call.Call.Ancestors()
                            .OfType<MethodDeclarationSyntax>()
                            .Take(1)
                            .AsMapped(test =>
                                new AsPair<TitledRun, PicturingTest>(
                                    picturing,
                                    () => TestWithLines(call.Call, test)
                                )
                            )
                    )
            )
    )
)
{
    private static PicturingTest TestWithLines(SyntaxNode node, MethodDeclarationSyntax test)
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

    // the use case and the title that the given call pictures, where it names both in place
    private static IEnumerable<TitledRun> Pictures(MemberCall call) =>
        Named(call.On)
            .SelectMany(useCase =>
                Titled(call.Call.ArgumentList)
                    .AsMapped(title => new TitledRun(useCase, title))
            );

    // the statement that pictures, or the expression of a test that is one
    private static (SyntaxNode First, SyntaxNode Last) Pictured(SyntaxNode picture) =>
        picture.AncestorsAndSelf()
            .OfType<StatementSyntax>()
            .Take(1)
            .AsMapped<StatementSyntax, (SyntaxNode First, SyntaxNode Last)>(statement => (statement, statement))
            .DefaultIfEmpty(
                picture.AncestorsAndSelf()
                    .OfType<ArrowExpressionClauseSyntax>()
                    .AsMapped<ArrowExpressionClauseSyntax, (SyntaxNode First, SyntaxNode Last)>(arrow => (arrow, arrow))
                    .DefaultIfEmpty((picture, picture))
                    .First()
            ).First();

    // the use case the given expression makes in place, where it makes one
    private static IEnumerable<string> Named(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .AsMapped(made =>
                new MadeClassAnswer()
                    .Of(made)
            );

    private static IEnumerable<string> Titled(ArgumentListSyntax arguments) =>
        arguments.Arguments
            .Take(1)
            .SelectMany(argument =>
                argument.ChildNodes()
                    .OfType<LiteralExpressionSyntax>()
            ).AsFiltered(literal => literal.IsKind(SyntaxKind.StringLiteralExpression))
            .AsMapped(literal => literal.Token.ValueText);

    // the test as it stands in its file, its attributes included, moved to the left edge
    private static string Unindented(MethodDeclarationSyntax test) =>
        new Unindented(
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
