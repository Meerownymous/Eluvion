using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Calls of a chain from its seed outwards, with the calls that a RetryingWhen repeats in front of it.</summary>
public sealed class FlatChainCalls(ExpressionSyntax chain) : EnumerableEnvelope<MemberCall>(
    new ChainCalls(chain)
        .SelectMany(call =>
            call.Name == "RetryingWhen"
                ? new RepeatedChain(call)
                    .SelectMany(repeated => new FlatChainCalls(repeated))
                    .Append(call)
                : [call]
        )
);
