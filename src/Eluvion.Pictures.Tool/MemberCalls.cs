using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Every call on a member among the given nodes themselves, in their order.</summary>
public sealed class MemberCalls(IEnumerable<SyntaxNode> nodes) : EnumerableEnvelope<MemberCall>(
    nodes.OfType<InvocationExpressionSyntax>()
        .SelectMany(call =>
            call.ChildNodes()
                .OfType<MemberAccessExpressionSyntax>()
                .AsMapped(access => new MemberCall(access.Name.Identifier.Text, call, access.OperatorToken, access.Expression))
        )
);

/// <summary>A call on a member: the name of the member, the call, the "." before the name and what it is called on.</summary>
public sealed record MemberCall(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On);
