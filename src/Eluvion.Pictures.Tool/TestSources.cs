using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The tests among the given sources that picture a use case, each as its source and the lines of it that are
/// pictured: the stretch of a <c>using var picture = new Pictured(…)</c> runs to the end of its block.
/// </summary>
public sealed class TestSources(IEnumerable<SyntaxTree> trees)
{
    private readonly Lazy<List<(string UseCase, string Title, string Source, int From, int To)>> tests = new(() => Read(trees));

    /// <summary>The source of the test that pictures the use case of the given name under the given title; none where no test does.</summary>
    public IEnumerable<string> Of(string useCase, string title) =>
        Found(useCase, title)
            .Select(test => test.Source);

    /// <summary>The first and the last line, counted from 0, of the test of the use case and title that it pictures; none where no test does.</summary>
    public IEnumerable<(int From, int To)> Stretch(string useCase, string title) =>
        Found(useCase, title)
            .Select(test => (test.From, test.To));

    private IEnumerable<(string UseCase, string Title, string Source, int From, int To)> Found(string useCase, string title) =>
        tests.Value.Where(test => test.UseCase == useCase && test.Title == title)
            // a stretch names no use case: its test is the one of the title that makes the use case
            .Concat(
                tests.Value.Where(test => test.UseCase == "" && test.Title == title && test.Source.Contains($"new {useCase}("))
            ).Take(1);

    private static List<(string, string, string, int, int)> Read(IEnumerable<SyntaxTree> trees) =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ).SelectMany(node =>
            Picturing(node)
                .SelectMany(picturing =>
                    node.AncestorsAndSelf()
                        .OfType<MethodDeclarationSyntax>()
                        .Take(1)
                        .Select(test => Read(picturing.UseCase, picturing.Title, node, test))
                )
        ).ToList();

    private static (string, string, string, int, int) Read(string useCase, string title, SyntaxNode node, MethodDeclarationSyntax test)
    {
        var (first, last) = Pictured(node);
        int Line(FileLinePositionSpan span, bool end) =>
            (end ? span.EndLinePosition : span.StartLinePosition).Line
            - test.GetLocation()
                .GetLineSpan()
                .StartLinePosition.Line;
        return (
            useCase,
            title,
            Unindented(test),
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
        );
    }

    // the use case and the title the given node pictures, where it pictures one
    private static IEnumerable<(string UseCase, string Title)> Picturing(SyntaxNode node) =>
        // new TimelinePosting(…).Pictured("Keeps the moment of posting")
        new[] { node }
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
                    .Where(access => access.Name.Identifier.Text == "Pictured")
                    .SelectMany(access =>
                        Named(access)
                            .SelectMany(useCase =>
                                Titled(call.ArgumentList)
                                    .Select(title => (useCase, title))
                            )
                    )
            ).Concat(
                new[] { node }
                    .OfType<ObjectCreationExpressionSyntax>()
                    .SelectMany(made =>
                        made.ChildNodes()
                            .OfType<ArgumentListSyntax>()
                            .SelectMany(arguments =>
                                // using (new Pictured("Keeps the moment of posting")) …
                                made.ChildNodes()
                                    .OfType<IdentifierNameSyntax>()
                                    .Where(named => named.Identifier.Text == "Pictured")
                                    .SelectMany(_ =>
                                        Titled(arguments)
                                            .Select(title => ("", title))
                                    )
                                    // new Pictured<T>("Keeps the moment of posting", new TimelinePosting(…))
                                    .Concat(
                                        made.ChildNodes()
                                            .OfType<GenericNameSyntax>()
                                            .Where(named => named.Identifier.Text == "Pictured" && arguments.Arguments.Count > 1)
                                            .SelectMany(_ =>
                                                Named(arguments.Arguments[1])
                                                    .SelectMany(useCase =>
                                                        Titled(arguments)
                                                            .Select(title => (useCase, title))
                                                    )
                                            )
                                    )
                            )
                    )
            );

    // the statements the picture is taken over: a using statement, a using declaration to the end of its block, or the
    // statement that pictures, or the expression of a test that is one
    private static (SyntaxNode First, SyntaxNode Last) Pictured(SyntaxNode picture) =>
        picture.AncestorsAndSelf()
            .OfType<StatementSyntax>()
            .Take(1)
            .Select(statement => Stated(picture, statement))
            .DefaultIfEmpty(
                picture.AncestorsAndSelf()
                    .OfType<ArrowExpressionClauseSyntax>()
                    .Select<ArrowExpressionClauseSyntax, (SyntaxNode First, SyntaxNode Last)>(arrow => (arrow, arrow))
                    .DefaultIfEmpty((picture, picture))
                    .First()
            ).First();

    // the statements a picture in the given statement is taken over: the using statement it stands in, the rest of the
    // block of a using declaration, or the statement alone
    private static (SyntaxNode First, SyntaxNode Last) Stated(SyntaxNode picture, StatementSyntax statement) =>
        picture.AncestorsAndSelf()
            .OfType<UsingStatementSyntax>()
            .Take(1)
            .Where(stretch =>
                TextSpan.FromBounds(stretch.OpenParenToken.Span.End, stretch.CloseParenToken.SpanStart)
                    .Contains(picture.Span)
            ).Select<UsingStatementSyntax, (SyntaxNode First, SyntaxNode Last)>(stretch => (stretch, stretch))
            .Concat(
                new[] { statement }
                    .OfType<LocalDeclarationStatementSyntax>()
                    .Where(declaration => declaration.UsingKeyword.RawKind > 0)
                    .SelectMany(declaration =>
                        declaration.Ancestors()
                            .Take(1)
                            .OfType<BlockSyntax>()
                            .Select<BlockSyntax, (SyntaxNode First, SyntaxNode Last)>(block => (statement, block.Statements.Last()))
                    )
            ).DefaultIfEmpty((statement, statement))
            .First();

    // the use case the given node holds, where a class is made in place there
    private static IEnumerable<string> Named(SyntaxNode holding) =>
        holding.ChildNodes()
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClass()
                    .Of(made.Type)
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
    private static string Unindented(MethodDeclarationSyntax test)
    {
        var lines = (test.GetLeadingTrivia()
            .LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia))
            .ToString() + test.WithoutLeadingTrivia()
                .WithoutTrailingTrivia()
                .ToString()
        ).Replace("\r\n", "\n")
            .Split('\n');
        var indent = lines.Where(line => line.Trim().Length > 0)
            .Min(line => line.Length - line.TrimStart().Length);
        return string.Join(
            "\n",
            lines.Select(line => line.Length >= indent ? line[indent..] : line.TrimStart())
        );
    }
}
