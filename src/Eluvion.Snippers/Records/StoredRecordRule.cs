using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Eluvion.Snippers.Records;

/// <summary>Rule that reports a stored record that a use case takes or returns, even inside another record.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StoredRecordRule : DiagnosticAnalyzer
{
    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV28_StoredRecord",
        "A stored record stays behind its boundary",
        "'{0}' lets a stored record cross {1}: {2}. Copy the values that the caller needs into a record of its own."
    ).Value();

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            var boundaryAsCrossings = BoundaryAsCrossings(start.Compilation, start.Options);
            start.RegisterSymbolAction(
                symbol => ReportDeclaration(symbol, boundaryAsCrossings, descriptor),
                SymbolKind.NamedType
            );
            start.RegisterOperationAction(
                operation => ReportResult(operation, boundaryAsCrossings, descriptor),
                OperationKind.ObjectCreation,
                OperationKind.Invocation
            );
        });
    }

    private static Func<INamedTypeSymbol, CancellationToken, IEnumerable<string>> BoundaryAsCrossings(
        Compilation compilation,
        AnalyzerOptions options
    )
    {
        var listed = new HashSet<INamedTypeSymbol>(
            new ListedSymbols(compilation, options),
            SymbolEqualityComparer.Default
        );
        var known = new ConcurrentDictionary<Compilation, (HashSet<INamedTypeSymbol> Declared, Dictionary<INamedTypeSymbol, string> PathByStored)>();
        return (boundary, token) =>
            boundary.TypeArguments
                .SelectMany(argument => new NamedParts(argument))
                .Any(part =>
                    new IsOfTheCode(part.ContainingAssembly, compilation, options)
                        .Holds()
                    || listed.Contains(part.OriginalDefinition)
                )
                    ? Crossings(boundary, token)
                    : Enumerable.Empty<string>();

        IEnumerable<string> Crossings(INamedTypeSymbol boundary, CancellationToken token)
        {
            lock (known)
            {
                var (declared, pathByStored) = known.GetOrAdd(compilation, _ => Stored(compilation, listed, options, token));
                return pathByStored.Count == 0
                    ? Enumerable.Empty<string>()
                    : new StoredCrossings(boundary, pathByStored, declared, token);
            }
        }
    }

    private static (HashSet<INamedTypeSymbol> Declared, Dictionary<INamedTypeSymbol, string> PathByStored) Stored(
        Compilation compilation,
        HashSet<INamedTypeSymbol> listed,
        AnalyzerOptions options,
        CancellationToken token
    )
    {
        var declared = new HashSet<INamedTypeSymbol>(
            new CodeSymbols(compilation, options),
            SymbolEqualityComparer.Default
        );
        return (
            declared,
            new StoredSymbols(compilation, declared, listed, options, token)
                .ToDictionary<(INamedTypeSymbol Symbol, string Path), INamedTypeSymbol, string>(
                    stored => stored.Symbol,
                    stored => stored.Path,
                    SymbolEqualityComparer.Default
                )
        );
    }

    private static void ReportDeclaration(
        SymbolAnalysisContext context,
        Func<INamedTypeSymbol, CancellationToken, IEnumerable<string>> boundaryAsCrossings,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Symbol is INamedTypeSymbol symbol)
        {
            var place = new AuthoredLocation(symbol, context.Options)
                .Value();
            foreach (var boundary in
                new Boundaries(symbol, place, context.Options)
                    .Where(boundary =>
                        !new IsInheritedInterface(symbol, boundary)
                            .Holds()
                    )
            )
                foreach (var crossing in boundaryAsCrossings(boundary, context.CancellationToken))
                    context.ReportDiagnostic(
                        Diagnostic.Create(descriptor, place, symbol.Name, boundary.Name, crossing)
                    );
        }
    }

    private static void ReportResult(
        OperationAnalysisContext context,
        Func<INamedTypeSymbol, CancellationToken, IEnumerable<string>> boundaryAsCrossings,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.Operation.Type is INamedTypeSymbol symbol)
        {
            var place = context.Operation
                .Syntax
                .GetLocation();
            foreach (var boundary in new Boundaries(symbol, place, context.Options))
                foreach (var crossing in
                    boundaryAsCrossings(boundary, context.CancellationToken)
                        .Except(
                            Sources(context.Operation, context.Compilation, context.Options)
                                .SelectMany(source => new NamedParts(source))
                                .SelectMany(source => new Boundaries(source, place, context.Options))
                                .SelectMany(source => boundaryAsCrossings(source, context.CancellationToken))
                        )
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            place,
                            context.Operation is IInvocationOperation call ? call.TargetMethod.Name : symbol.Name,
                            boundary.Name,
                            crossing
                        )
                    );
        }
    }

    private static IEnumerable<ITypeSymbol> Sources(
        IOperation operation,
        Compilation compilation,
        AnalyzerOptions options
    ) =>
        operation switch
        {
            IObjectCreationOperation { Type: { } created } creation =>
                creation.Arguments
                    .Select(argument => argument.Parameter?.Type)
                    .Append(created.OriginalDefinition)
                    .OfType<ITypeSymbol>(),
            IInvocationOperation call =>
                call.Arguments
                    .Select(argument => argument.Parameter?.Type)
                    .Append(call.Instance?.Type)
                    .Concat(
                        new[] { call.TargetMethod.OriginalDefinition }
                            .Where(method =>
                                new IsOfTheCode(method.ContainingAssembly, compilation, options)
                                    .Holds()
                            ).Select(method => method.ReturnType)
                    ).OfType<ITypeSymbol>(),
            _ => Enumerable.Empty<ITypeSymbol>()
        };
}
