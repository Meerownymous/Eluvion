using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Values that the expression turns into a seed with AsSeed, such as the wish in wish.AsSeed().</summary>
public sealed class SeededValues(ExpressionSyntax expression) : EnumerableEnvelope<ExpressionSyntax>(
    new MemberCalls([expression])
        .AsFiltered(call => call.Name == "AsSeed")
        .AsMapped(call => call.On)
);
