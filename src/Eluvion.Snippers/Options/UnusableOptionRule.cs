using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Snippers.Options;

/// <summary>Rule that reports an option that no rule can use, such as one with a misspelled key.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class UnusableOptionRule : DiagnosticAnalyzer
{
    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV29_UnusableOption",
        "An option does something",
        "{0} As long as the option is wrong, a rule may miss code that breaks it."
    ).Value();

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationAction(compilation => Report(compilation, descriptor));
    }

    private static void Report(CompilationAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        foreach (var (mistake, place) in MistakesOfOptions(context))
            context.ReportDiagnostic(
                Diagnostic.Create(descriptor, place, mistake)
            );
    }

    private static IEnumerable<(string Mistake, Location Place)> MistakesOfOptions(CompilationAnalysisContext context) =>
        AuthoredFiles(context)
            .Select(file => (File: file, Options: context.Options.AnalyzerConfigOptionsProvider.GetOptions(file)))
            .SelectMany(source =>
                source.Options
                    .Keys
                    .Where(key => key.StartsWith("eluvion.", StringComparison.Ordinal))
                    .Select(key =>
                        (
                            Key: key,
                            Names: string.Join(",", new ListedNames(source.Options, key)),
                            source.Options,
                            source.File
                        )
                    )
            ).GroupBy(option => (option.Key, option.Names))
            .Select(alike => alike.First())
            .SelectMany(option =>
                new OptionMistakes(option.Key, option.Options, context.Compilation)
                    .Select(mistake => (mistake, Location.Create(option.File, new TextSpan(0, 0))))
            );

    private static IEnumerable<SyntaxTree> AuthoredFiles(CompilationAnalysisContext context) =>
        context.Compilation
            .SyntaxTrees
            .Where(file =>
                !new IsGenerated(file, context.Options)
                    .Holds()
            );
}
