using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The tests among the given sources that picture a use case, by the run each pictures, with the lines of its picture.</summary>
public sealed class TestSources : ReadOnlyDictionaryEnvelope<TitledRun, PicturingTest>
{
    /// <summary>The tests among the given sources that picture a use case, by the run each pictures.</summary>
    public TestSources(IEnumerable<SyntaxTree> trees) : this(new Lazy<ILookup<TitledRun, PicturingTest>>(() => Read(trees)))
    { }

    private TestSources(Lazy<ILookup<TitledRun, PicturingTest>> tests) : base(
        () => tests.Value.Select(pictured => pictured.Key),
        run => tests.Value[run]
    )
    { }

    private static ILookup<TitledRun, PicturingTest> Read(IEnumerable<SyntaxTree> trees) =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
        ).SelectMany(node =>
            Picturing(node)
                .SelectMany(picturing =>
                    node.AncestorsAndSelf()
                        .OfType<MethodDeclarationSyntax>()
                        .Take(1)
                        .Select(test => (Run: picturing, Test: Read(node, test)))
                )
        ).ToLookup(pictured => pictured.Run, pictured => pictured.Test);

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
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
                    .Where(access => access.Name.Identifier.Text == "Pictured")
                    .SelectMany(access =>
                        Named(access)
                            .SelectMany(useCase =>
                                Titled(call.ArgumentList)
                                    .Select(title => new TitledRun(useCase, title))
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
