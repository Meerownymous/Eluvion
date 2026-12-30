using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Expressions passed to the call, in order.</summary>
public sealed class HandedExpressions(MemberCall call) : EnumerableEnvelope<ExpressionSyntax>(
    call.Call.ArgumentList.Arguments.AsMapped(argument => argument.Expression)
);
