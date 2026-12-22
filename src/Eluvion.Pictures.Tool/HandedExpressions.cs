using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The expressions that the given call is handed, in their order.</summary>
public sealed class HandedExpressions(MemberCall call) : EnumerableEnvelope<ExpressionSyntax>(
    call.Call.ArgumentList.Arguments.AsMapped(argument => argument.Expression)
);
