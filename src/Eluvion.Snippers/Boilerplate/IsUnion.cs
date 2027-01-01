using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Whether the class is OneOf or OneOfBase from the OneOf package, with any number of cases.</summary>
public sealed class IsUnion(INamedTypeSymbol symbol) : FactEnvelope(() =>
    symbol.Name is "OneOf" or "OneOfBase" && symbol.ContainingNamespace.ToDisplayString() == "OneOf"
);
