using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Map;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Tests that picture a use case, found by the run they picture, each with the lines of its picture.</summary>
public sealed class PicturingTests(IEnumerable<SyntaxTree> trees) : MapEnvelope<TitledRun, PicturingTest>(
    new FirstPairMap<TitledRun, PicturingTest>(() =>
        new MemberCalls(
            new SourceNodes<SyntaxNode>(trees)
        ).AsFiltered(call => call.Name == "Pictured")
            .SelectMany(call =>
                TitledRuns(call)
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
        var (first, last) = SurroundingStatementOrBody(node);
        int Line(FileLinePositionSpan span, bool end) =>
            (end ? span.EndLinePosition : span.StartLinePosition).Line
            - test.GetLocation()
                .GetLineSpan()
                .StartLinePosition.Line;
        return new PicturingTest(
            UnindentedWithAttributes(test),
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

    private static IEnumerable<TitledRun> TitledRuns(MemberCall call) =>
        MadeUseCase(call.On)
            .SelectMany(useCase =>
                Titled(call)
                    .AsMapped(title => new TitledRun(useCase, title))
            );

    private static (SyntaxNode First, SyntaxNode Last) SurroundingStatementOrBody(SyntaxNode picture) =>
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

    private static IEnumerable<string> MadeUseCase(ExpressionSyntax expression) =>
        new MadeObjectAnswer()
            .Of(expression)
            .AsMapped(made =>
                new MadeClassAnswer()
                    .Of(made)
            );

    private static IEnumerable<string> Titled(MemberCall call) =>
        new HandedExpressions(call)
            .Take(1)
            .OfType<LiteralExpressionSyntax>()
            .AsFiltered(literal => literal.IsKind(SyntaxKind.StringLiteralExpression))
            .AsMapped(literal => literal.Token.ValueText);

    private static string UnindentedWithAttributes(MethodDeclarationSyntax test) =>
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

/// <summary>Run of a use case that a test pictures, identified by the use case's name and the picture's title.</summary>
public sealed record TitledRun(string UseCase, string Title);

/// <summary>Test that pictures a run, with its source and the first and last line of the picture, counted from 0.</summary>
public sealed record PicturingTest(string Source, (int From, int To) Lines);
