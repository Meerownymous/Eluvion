using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The tests among the given sources that picture a use case, by the run each pictures, with the lines of its picture.</summary>
public sealed class TestSources(IEnumerable<SyntaxTree> trees) : IReadOnlyDictionary<TitledRun, PicturingTest>
{
    private readonly Lazy<List<(string UseCase, string Title, string Source, int From, int To)>> tests = new(() => Read(trees));

    public PicturingTest this[TitledRun key] =>
        TryGetValue(key, out var test) ? test : throw new KeyNotFoundException($"{key}");

    public IEnumerable<TitledRun> Keys =>
        tests.Value.Select(test => new TitledRun(test.UseCase, test.Title))
            .Distinct();

    public IEnumerable<PicturingTest> Values =>
        Keys.Select(key => this[key]);

    public int Count =>
        Keys.Count();

    public bool ContainsKey(TitledRun key) =>
        Found(key)
            .Any();

    public bool TryGetValue(TitledRun key, out PicturingTest value)
    {
        value = Found(key)
            .FirstOrDefault(
                new PicturingTest("", (0, 0))
            );
        return ContainsKey(key);
    }

    public IEnumerator<KeyValuePair<TitledRun, PicturingTest>> GetEnumerator() =>
        Keys.Select(key => new KeyValuePair<TitledRun, PicturingTest>(key, this[key]))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<PicturingTest> Found(TitledRun run) =>
        tests.Value.Where(test => test.UseCase == run.UseCase && test.Title == run.Title)
            .Take(1)
            .Select(test => new PicturingTest(test.Source, (test.From, test.To)));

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

    // the use case the given node holds, where a class is made in place there
    private static IEnumerable<string> Named(SyntaxNode holding) =>
        holding.ChildNodes()
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClassAnswer()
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

/// <summary>A run of a use case that a test pictures, by the name of the use case and the title of the picture.</summary>
public sealed record TitledRun(string UseCase, string Title);

/// <summary>The test that pictures a run: its source, and the first and the last line of the picture, counted from 0.</summary>
public sealed record PicturingTest(string Source, (int From, int To) Lines);
