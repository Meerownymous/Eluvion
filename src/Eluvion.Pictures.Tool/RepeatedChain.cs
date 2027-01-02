using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Chain that a RetryingWhen repeats, or nothing if its code doesn't show the chain.</summary>
public sealed class RepeatedChain(MemberCall retry) : EnumerableEnvelope<InvocationExpressionSyntax>(
    new HandedExpressions(retry)
        .TakeLast(1)
        .Select(repeated =>
            new UnwrappedAnswer()
                .Of(repeated)
        ).OfType<InvocationExpressionSyntax>()
);
