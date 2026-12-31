using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Rule that reports a class whose input or result is a record that isn't nested in it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ForeignRecordRule : DiagnosticAnalyzer
{
    private const string INPUT_NAME = "Wish";

    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV25_ForeignRecord",
        "A use case declares its own input and outcome",
        "'{0}' {1} '{2}', which {3}."
    ).Value();

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSymbolAction(symbol => Report(symbol, descriptor), SymbolKind.NamedType);
    }

    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (context.Symbol is INamedTypeSymbol symbol)
        {
            var place = new AuthoredLocation(symbol, context.Options)
                .Value();
            var unions = new ListedNames(context.Options, place, "eluvion.union_types")
                .ToArray();
            foreach (var (verb, record, mistake) in
                new ShapedBoundaries(symbol, place, context.Options)
                    .Where(boundary =>
                        !new IsInheritedInterface(symbol, boundary)
                            .Holds()
                        && !new IsDecorator(symbol, boundary, unions, context.Options)
                            .Holds()
                    ).SelectMany(boundary =>
                        Foreign(symbol, new BoundaryInputs(boundary, unions), context.Options)
                            .Select(part => ("takes", part.Name, $"{Origin(part, context.Options)}. Nest a record '{INPUT_NAME}' in '{symbol.Name}' for what it takes{DecoratorHint(symbol, part, context.Options)}"))
                            .Concat(
                                Misnamed(symbol, new BoundaryInputs(boundary, unions))
                                    .Select(record => ("takes", record, $"has another name than '{INPUT_NAME}'. Rename it"))
                            ).Concat(
                                Foreign(symbol, new BoundaryResults(boundary, unions), context.Options)
                                    .Select(part => ("returns", part.Name, $"{Origin(part, context.Options)}. Nest a record in '{symbol.Name}' for what it returns{DecoratorHint(symbol, part, context.Options)}{UnionHint(boundary)}"))
                            )
                    ).Distinct()
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(descriptor, place, symbol.Name, verb, record, mistake)
                );
        }
    }

    private static string Origin(INamedTypeSymbol part, AnalyzerOptions options) =>
        IsOfUseCase(part, options) ? $"belongs to '{part.ContainingType.Name}'" : "is declared elsewhere";

    private static string DecoratorHint(INamedTypeSymbol symbol, INamedTypeSymbol part, AnalyzerOptions options) =>
        symbol.TypeKind != TypeKind.Interface && IsOfUseCase(part, options)
            ? $". A decorator with the same input and outcome takes '{part.ContainingType.Name}' in its constructor instead"
            : string.Empty;

    private static bool IsOfUseCase(INamedTypeSymbol part, AnalyzerOptions options) =>
        part.ContainingType is { } owner && HasBoundary(owner, options);

    private static bool HasBoundary(INamedTypeSymbol symbol, AnalyzerOptions options) =>
        new Boundaries(
            symbol,
            new AuthoredLocation(symbol, options)
                .Value(),
            options
        ).Any();

    private static string UnionHint(INamedTypeSymbol boundary) =>
        string.Concat(
            boundary.TypeArguments
                .Skip(boundary.Arity - 1)
                .OfType<INamedTypeSymbol>()
                .Where(result =>
                    new IsUnion(result)
                        .Holds()
                ).Select(_ => ". In a union, the result is the first case")
        );

    private static IEnumerable<INamedTypeSymbol> Foreign(
        INamedTypeSymbol symbol,
        IEnumerable<INamedTypeSymbol> parts,
        AnalyzerOptions options
    ) =>
        parts.Where(part =>
            new IsDataRecord(part, symbol.ContainingAssembly)
                .Holds()
            && !IsOfLineage(part, symbol, options)
        );

    private static IEnumerable<string> Misnamed(INamedTypeSymbol symbol, IEnumerable<INamedTypeSymbol> parts) =>
        parts.Where(part =>
            part.TypeKind != TypeKind.Enum
            && part.Name != INPUT_NAME
            && SymbolEqualityComparer.Default.Equals(part.ContainingType?.OriginalDefinition, symbol)
        ).Select(part => part.Name);

    private static bool IsOfLineage(INamedTypeSymbol part, INamedTypeSymbol symbol, AnalyzerOptions options) =>
        new Lineage(symbol)
            .Where(ancestor => HasBoundary(ancestor, options))
            .Any(ancestor => SymbolEqualityComparer.Default.Equals(part.ContainingType?.OriginalDefinition, ancestor.OriginalDefinition));
}
