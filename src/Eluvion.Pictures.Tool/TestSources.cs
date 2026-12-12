using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The tests among the given sources that picture a use case, each as its source and the lines of it that are
/// pictured: the stretch of a <c>using var picture = new Pictured(…)</c> runs to the end of its block.
/// </summary>
public sealed class TestSources(IEnumerable<SyntaxTree> trees)
{
    private readonly Lazy<List<(string UseCase, string Title, string Source, int From, int To)>> tests = new(() => Read(trees));

    /// <summary>The source of the test that pictures the use case of the given name under the given title; none where no test does.</summary>
    public string? Of(string useCase, string title) => Found(useCase, title)?.Source;

    /// <summary>The first and the last line, counted from 0, of the test of the use case and title that it pictures; none where no test does.</summary>
    public (int From, int To)? Stretch(string useCase, string title) =>
        Found(useCase, title) is { } test ? (test.From, test.To) : null;

    private (string UseCase, string Title, string Source, int From, int To)? Found(string useCase, string title) =>
        tests.Value.Where(test => test.UseCase == useCase && test.Title == title)
            // a stretch names no use case: its test is the one of the title that makes the use case
            .Concat(
                tests.Value.Where(test => test.UseCase == "" && test.Title == title && test.Source.Contains($"new {useCase}("))
            )
            .Cast<(string, string, string, int, int)?>()
            .FirstOrDefault();

    private static List<(string, string, string, int, int)> Read(IEnumerable<SyntaxTree> trees)
    {
        var tests = new List<(string, string, string, int, int)>();
        foreach (var node in trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ))
        {
            var (useCase, title) = node switch
            {
                // new TimelinePosting(…).Pictured("Keeps the moment of posting")
                InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Pictured" } access } call
                    => (Named(access.Expression), Titled(call.ArgumentList.Arguments)),
                // using (new Pictured("Keeps the moment of posting")) …
                ObjectCreationExpressionSyntax { Type: IdentifierNameSyntax { Identifier.Text: "Pictured" } } stretch when stretch.ArgumentList is { } arguments
                    => ("", Titled(arguments.Arguments)),
                // new Pictured<T>("Keeps the moment of posting", new TimelinePosting(…))
                ObjectCreationExpressionSyntax { Type: GenericNameSyntax { Identifier.Text: "Pictured" } } made when made.ArgumentList is { Arguments.Count: > 1 } arguments
                    => (Named(arguments.Arguments[1].Expression), Titled(arguments.Arguments)),
                _ => (null, null)
            };
            if (useCase is null || title is null || node.FirstAncestorOrSelf<MethodDeclarationSyntax>() is not { } test) continue;
            var (first, last) = Pictured(node);
            int Line(SyntaxNode at, bool end) =>
                (end
                    ? at.GetLocation()
                        .GetLineSpan().EndLinePosition
                    : at.GetLocation()
                        .GetLineSpan().StartLinePosition
                ).Line
                - test.GetLocation()
                    .GetLineSpan().StartLinePosition.Line;
            tests.Add(
                (useCase, title, Unindented(test), Line(first, false), Line(last, true))
            );
        }
        return tests;
    }

    // the statements the picture is taken over: a using statement, a using declaration to the end of its block, or the
    // statement that pictures, or the expression of a test that is one
    private static (SyntaxNode First, SyntaxNode Last) Pictured(SyntaxNode picture)
    {
        if (picture.FirstAncestorOrSelf<StatementSyntax>() is null)
            return picture.FirstAncestorOrSelf<ArrowExpressionClauseSyntax>() is { } arrow ? (arrow, arrow) : (picture, picture);
        if (picture.FirstAncestorOrSelf<UsingStatementSyntax>() is { } stretch && (stretch.Expression?.Span
            .Contains(picture.Span) ?? stretch.Declaration!.Span.Contains(picture.Span)
        ))
            return (stretch, stretch);
        var statement = picture.FirstAncestorOrSelf<StatementSyntax>()!;
        return statement is LocalDeclarationStatementSyntax { UsingKeyword.RawKind: > 0 } && statement.Parent is BlockSyntax block
            ? (statement, block.Statements.Last())
            : (statement, statement);
    }

    private static string? Named(ExpressionSyntax made) => made switch
    {
        ObjectCreationExpressionSyntax { Type: GenericNameSyntax generic } => generic.Identifier.Text,
        ObjectCreationExpressionSyntax { Type: QualifiedNameSyntax qualified } => qualified.Right.Identifier.Text,
        ObjectCreationExpressionSyntax creation => creation.Type.ToString(),
        _ => null
    };

    private static string? Titled(SeparatedSyntaxList<ArgumentSyntax> arguments) =>
        arguments.FirstOrDefault()?.Expression is LiteralExpressionSyntax literal && literal.IsKind(SyntaxKind.StringLiteralExpression)
            ? literal.Token.ValueText
            : null;

    // the test as it stands in its file, its attributes included, moved to the left edge
    private static string Unindented(MethodDeclarationSyntax test)
    {
        var lines = (test.GetLeadingTrivia()
            .LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            .ToString() + test.WithoutLeadingTrivia()
                .WithoutTrailingTrivia()
                .ToString()
        )
            .Replace("\r\n", "\n")
            .Split('\n');
        var indent = lines.Where(line => line.Trim().Length > 0)
            .Min(line => line.Length - line.TrimStart().Length);
        return string.Join(
            "\n",
            lines.Select(line => line.Length >= indent ? line[indent..] : line.TrimStart())
        );
    }
}
