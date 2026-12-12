using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The tests among the given sources that picture a use case, each as its source.</summary>
public sealed class TestSources(IEnumerable<SyntaxTree> trees)
{
    private readonly Lazy<List<(string UseCase, string Title, string Source)>> tests = new(() => Read(trees));

    /// <summary>The source of the test that pictures the use case of the given name under the given title; none where no test does.</summary>
    public string? Of(string useCase, string title) =>
        tests.Value.Where(test => test.UseCase == useCase && test.Title == title)
            // a stretch names no use case: its test is the one of the title that makes the use case
            .Concat(tests.Value.Where(test => test.UseCase == "" && test.Title == title && test.Source.Contains($"new {useCase}(")))
            .Select(test => test.Source)
            .FirstOrDefault();

    private static List<(string, string, string)> Read(IEnumerable<SyntaxTree> trees)
    {
        var tests = new List<(string, string, string)>();
        foreach (var node in trees.SelectMany(tree => tree.GetRoot().DescendantNodes()))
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
            tests.Add((useCase, title, Unindented(test)));
        }
        return tests;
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
        var lines = (test.GetLeadingTrivia().LastOrDefault(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia)).ToString() + test.WithoutLeadingTrivia().WithoutTrailingTrivia().ToString())
            .Replace("\r\n", "\n").Split('\n');
        var indent = lines.Where(line => line.Trim().Length > 0).Min(line => line.Length - line.TrimStart().Length);
        return string.Join("\n", lines.Select(line => line.Length >= indent ? line[indent..] : line.TrimStart()));
    }
}
