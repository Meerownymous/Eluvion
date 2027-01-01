using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

namespace Eluvion.Snippers.Records;

/// <summary>Rule that reports what a use case shows besides its input and its outcome.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SurplusNestingRule() : RuleEnvelope(
    "ELV27_SurplusNesting",
    "A use case shows only its input and its outcome",
    "'{0}' is nested in '{1}', but is neither its input nor its outcome. Nest a part in the record that contains it, make a helper private, and give a refusal its own file.",
    DiagnosticSeverity.Error,
    new SymbolInspection<INamedTypeSymbol>(Report, SymbolKind.NamedType)
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol symbol, DiagnosticDescriptor descriptor)
    {
        var place = new AuthoredLocation(symbol, context.Options)
            .Value();
        var boundaries = new ShapedBoundaries(symbol, place, context.Options)
            .ToImmutableArray();
        var contracts = new NestedContracts(
            symbol,
            boundaries,
            new ListedNames(context.Options, place, "eluvion.union_types")
                .ToArray()
        );
        foreach (var nested in
            symbol.GetTypeMembers()
                .Where(nested =>
                    boundaries.Length > 0
                    && nested.TypeKind != TypeKind.Enum
                    && !new IsHidden(nested)
                        .Holds()
                ).Except<INamedTypeSymbol>(contracts, SymbolEqualityComparer.Default)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    new AuthoredLocation(nested, context.Options)
                        .Value(),
                    nested.Name,
                    symbol.Name
                )
            );
    }
}
