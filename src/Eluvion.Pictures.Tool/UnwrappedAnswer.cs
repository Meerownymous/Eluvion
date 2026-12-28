using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>What is left of a node without its lambdas, its awaits and its outer Yield.</summary>
public sealed class UnwrappedAnswer : CSharpSyntaxVisitor<SyntaxNode>, IAnswer<SyntaxNode>
{
    public SyntaxNode Of(SyntaxNode node) =>
        new VisitedAnswer<SyntaxNode>(this)
            .Of(node);

    public override SyntaxNode VisitSimpleLambdaExpression(SimpleLambdaExpressionSyntax node) => Of(node.Body);

    public override SyntaxNode VisitParenthesizedLambdaExpression(ParenthesizedLambdaExpressionSyntax node) => Of(node.Body);

    public override SyntaxNode VisitAwaitExpression(AwaitExpressionSyntax node) => Of(node.Expression);

    public override SyntaxNode VisitInvocationExpression(InvocationExpressionSyntax node) =>
        new MemberCalls([node])
            .Where(call => call.Name == "Yield")
            .Select(call => call.On)
            .FirstOrDefault<SyntaxNode>(node);

    public override SyntaxNode DefaultVisit(SyntaxNode node) => node;
}
