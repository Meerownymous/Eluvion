using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Analyzers;

/// <summary>ELV18, reported for every null-forgiving <c>!</c>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedNullForgiving() : FlaggedSyntax(
    Elv18,
    SyntaxKind.SuppressNullableWarningExpression
)
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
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
}
