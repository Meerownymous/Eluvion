using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Rule that reports a record that is part of an input or an outcome and isn't nested in it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ScatteredPartRule : DiagnosticAnalyzer
{
    private readonly IInspection inspection = new SymbolInspection(Report);

    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV26_ScatteredPart",
        "The parts of an input or an outcome are nested in it",
        "'{0}' contains '{1}' in {2}, which is declared outside of it. Nest a record in '{0}' with the values that this part needs."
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
            var unions = new ListedNames(context.Options, place, "eluvion.union_types")
                .ToArray();
            var contracts = new NestedContracts(
                symbol,
                new ShapedBoundaries(symbol, place, context.Options),
                unions
            ).ToArray();
            foreach (var contract in contracts.Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default))
                foreach (var (part, path) in
                    Scattered(contract, unions, context.CancellationToken)
                        .Where(scattered =>
                            !SymbolEqualityComparer.Default.Equals(scattered.Part.ContainingType, symbol)
                            || contracts.Contains(scattered.Part, SymbolEqualityComparer.Default)
                        )
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            new AuthoredLocation(contract, context.Options)
                                .Value(),
                            contract.Name,
                            part.Name,
                            path
                        )
                    );
        }
    }

    private static IEnumerable<(INamedTypeSymbol Part, string Path)> Scattered(
        INamedTypeSymbol contract,
        IReadOnlyCollection<string> unions,
        CancellationToken token
    ) =>
        new ReachedSymbols(
            new DeclaredSymbols(contract)
                .Prepend(contract),
            written => new CarriedParts(written, unions),
            reached =>
                IsWithin(reached, contract)
                    ? new HandedOutValues(reached)
                        .Select(value => ($".{value.Name}", value.Symbol))
                    : Enumerable.Empty<(string, ITypeSymbol)>(),
            token
        ).Where(reached =>
            !IsWithin(reached.Symbol, contract)
            && new IsDataRecord(reached.Symbol, contract.ContainingAssembly)
                .Holds()
        );

    private static bool IsWithin(INamedTypeSymbol symbol, INamedTypeSymbol contract) =>
        SymbolEqualityComparer.Default.Equals(symbol, contract)
        || symbol.ContainingType is { } outer
        && IsWithin(outer.OriginalDefinition, contract);
}
