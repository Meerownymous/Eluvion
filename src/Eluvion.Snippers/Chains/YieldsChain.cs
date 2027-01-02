using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

namespace Eluvion.Snippers.Chains;

/// <summary>Whether the value of the expression is one of the given interfaces of a chain or implements one.</summary>
public sealed class YieldsChain(SyntaxNode expression, SyntaxNodeAnalysisContext context, ImmutableHashSet<ISymbol> interfaces)
    : FactEnvelope(() =>
        new[]
        {
            context.SemanticModel
                .GetTypeInfo(expression, context.CancellationToken)
                .Type
        }.OfType<ITypeSymbol>()
            .Any(yielded =>
                interfaces.Contains(yielded.OriginalDefinition)
                || yielded.AllInterfaces.Any(implemented => interfaces.Contains(implemented.OriginalDefinition))
            )
    );
