using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The values that the given expression makes a seed by AsSeed, as the wish in wish.AsSeed().</summary>
public sealed class SeededValues(ExpressionSyntax expression) : EnumerableEnvelope<ExpressionSyntax>(
    new MemberCalls([expression])
        .AsFiltered(call => call.Name == "AsSeed")
        .AsMapped(call => call.On)
);
