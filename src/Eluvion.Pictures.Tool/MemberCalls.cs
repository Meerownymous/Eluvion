using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The given expression as a call on a member: its name, the call, the "." before it and what it is called on.</summary>
public sealed class MemberCalls(ExpressionSyntax expression)
    : EnumerableEnvelope<(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On)>(
        new[] { expression }
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
                    .Select(access => (access.Name.Identifier.Text, call, access.OperatorToken, access.Expression))
            )
    );
