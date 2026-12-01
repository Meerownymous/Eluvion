using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Analyzers;

/// <summary>ELV18, reported for every null-forgiving <c>!</c> the compiler walks past.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedNullForgiving : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Elv18 =
        new DiagnosticDescriptor(
            id: "ELV18",
            title: "No null-forgiving !",
            messageFormat:
                "Remove the '!' and make the value one that cannot be null - "
                + "Arrived<T> turns a value from outside into one the chain can carry",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A null-forgiving operator overrules the compiler where it says a value may be "
                + "absent, so what the design should settle is postponed to the run that throws.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#elegant-objects"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv18);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            found => found.ReportDiagnostic(Diagnostic.Create(Elv18, found.Node.GetLocation())),
            SyntaxKind.SuppressNullableWarningExpression
        );
    }
}
