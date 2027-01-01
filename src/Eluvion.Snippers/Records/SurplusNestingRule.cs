using System.Collections.Immutable;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Rule that reports what a use case shows besides its input and its outcome.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SurplusNestingRule : DiagnosticAnalyzer
{
    private readonly IInspection inspection = new SymbolInspection(Report);

    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV27_SurplusNesting",
        "A use case shows only its input and its outcome",
        "'{0}' is nested in '{1}', but is neither its input nor its outcome. Nest a part in the record that contains it, make a helper private, and give a refusal its own file."
    ).Value();

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        inspection.Begin(context, descriptor);
    }

    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (context.Symbol is INamedTypeSymbol symbol)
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
}
