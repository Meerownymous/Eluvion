using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV16, reported for every type test, every pattern that names a type and every call that
/// asks a value for its type.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedTypeInspection() : FlaggedSyntax(
    Elv16,
    Flagged,
    SyntaxKind.IsExpression,
    SyntaxKind.DeclarationPattern,
    SyntaxKind.TypePattern,
    SyntaxKind.RecursivePattern,
    SyntaxKind.InvocationExpression
)
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv16 =
        new DiagnosticDescriptor(
            id: "ELV16",
            title: "No type inspection",
            messageFormat:
                "Stop asking what the value is and let it answer for itself - "
                + "a method on its interface each implementation answers its own way",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "Asking a value for its type moves a decision the design should carry into the "
                + "run, and the next implementation is one the question has not heard of.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#elegant-objects"
        );

    /// <summary>
    /// Whether the node the compiler walked past asks about a type. A type test and a pattern
    /// that names one always do; a call does where it is GetType, which hands back the type a
    /// value turned out to have, and a pattern with a property clause does where it opens with
    /// a type. A pattern that asks about a value - "is null", "is false", "is { Length: 0 }" -
    /// is a different question and travels past, as does every other call.
    /// </summary>
    private static bool Flagged(SyntaxNodeAnalysisContext context)
    {
        if (context.Node.IsKind(SyntaxKind.InvocationExpression))
            return AskingForTheType(context);
        if (context.Node.IsKind(SyntaxKind.RecursivePattern))
            return OpeningWithAType(context);
        return true;
    }

    /// <summary>Whether the pattern opens with a type, as "Exception { Message: \"\" }" does.</summary>
    private static bool OpeningWithAType(SyntaxNodeAnalysisContext context)
    {
        // A pattern with nothing to open with asks about no type - see Null At The Boundary.
        SyntaxNode? opening = context.Node.ChildNodes()
            .FirstOrDefault();
        if (opening is null)
            return false;
        ISymbol? named = context.SemanticModel.GetSymbolInfo(opening, context.CancellationToken).Symbol;
        return named?.Kind is SymbolKind.NamedType or SymbolKind.ArrayType or SymbolKind.TypeParameter;
    }

    /// <summary>Whether the call is one of the two GetType methods the framework answers with a type.</summary>
    private static bool AskingForTheType(SyntaxNodeAnalysisContext context)
    {
        ISymbol? called = context.SemanticModel.GetSymbolInfo(context.Node, context.CancellationToken).Symbol;
        // nameof reads like a call and is none: it has no symbol, and it is a compile-time
        // constant. A call the model cannot name asks nothing - see Null At The Boundary.
        if (called is null)
            return false;
        return called.Name == "GetType"
            && (
                called.ContainingType?.SpecialType == SpecialType.System_Object
                || SymbolEqualityComparer.Default.Equals(
                    called.ContainingType,
                    context.Compilation.GetTypeByMetadataName("System.Type")
                )
            );
    }
}
