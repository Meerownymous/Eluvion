using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The calls of the given chain from its seed outwards, its AsSeed left out.</summary>
public sealed class ChainCalls(ExpressionSyntax chain) : EnumerableEnvelope<MemberCall>(
    new MemberCalls([chain])
        .AsFiltered(call => call.Name != "AsSeed")
        .SelectMany(call =>
            new ChainCalls(call.On)
                .Append(call)
        )
);
