using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Node without the lambdas, blocks, awaits and outer Yield around it.</summary>
public sealed class UnwrappedAnswer : CSharpSyntaxVisitor<SyntaxNode>, IAnswer<SyntaxNode>
{
    public SyntaxNode Of(SyntaxNode node) =>
        new NoNull<SyntaxNode>(() => Visit(node))
            .Value();

    public override SyntaxNode VisitSimpleLambdaExpression(SimpleLambdaExpressionSyntax node) => Of(node.Body);

    public override SyntaxNode VisitParenthesizedLambdaExpression(ParenthesizedLambdaExpressionSyntax node) => Of(node.Body);

    public override SyntaxNode VisitBlock(BlockSyntax node) =>
        new[] { node }
            .Where(new ShowsWholeChain().Holds)
            .SelectMany(block => block.Statements)
            .OfType<ReturnStatementSyntax>()
            .SelectMany(returned => returned.ChildNodes())
            .FirstOrDefault(node);

    public override SyntaxNode VisitAwaitExpression(AwaitExpressionSyntax node) => Of(node.Expression);

    public override SyntaxNode VisitInvocationExpression(InvocationExpressionSyntax node) =>
        new MemberCalls([node])
            .Where(call => call.Name == "Yield")
            .Select(call => call.On)
            .FirstOrDefault<SyntaxNode>(node);

    public override SyntaxNode DefaultVisit(SyntaxNode node) => node;
}
