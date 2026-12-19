using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>ELV15, reported for every reference cast, every unboxing and every <c>as</c>.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedCast() : FlaggedSyntax(
    Elv15,
    Flagged,
    SyntaxKind.CastExpression,
    SyntaxKind.AsExpression
)
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv15 =
        new DiagnosticDescriptor(
            id: "ELV15",
            title: "No casting",
            messageFormat:
                "Drop the cast and have the value arrive with the type it needs - "
                + "a type parameter the caller names, or a wrapper that holds the narrower type",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A cast names the type a value is to have and leaves the run to agree or throw, "
                + "so what the design should settle is postponed to run time.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#elegant-objects"
        );

    /// <summary>Whether the node the compiler walked past names a type rather than converting a value.</summary>
    private static bool Flagged(SyntaxNodeAnalysisContext context) =>
        context.Node.IsKind(SyntaxKind.AsExpression)
        || DecidingAType(context);

    /// <summary>
    /// Whether the cast hands the run a type to agree with. A reference conversion does, and so
    /// does an unboxing: the type is written down and the run is the one that has to match it.
    /// A conversion of the value does not - a numeric one converts what it is given, and a cast
    /// of an expression that has no type of its own, a lambda or a method group, is what gives
    /// it the type an overload asks for.
    /// </summary>
    private static bool DecidingAType(SyntaxNodeAnalysisContext context)
    {
        // A cast's child nodes are the type it names and the expression it converts, in that order.
        SyntaxNode converted = Unparenthesized(
            context.Node.ChildNodes()
                .Last()
        );
        ITypeSymbol? from = context.SemanticModel.GetTypeInfo(converted, context.CancellationToken).Type;
        ITypeSymbol? to = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken).Type;
        // A lambda and a method group have no type of their own, and a type the model cannot
        // name is a type this rule has nothing to say about - see Null At The Boundary.
        if (from is null || to is null)
            return false;
        Conversion conversion = context.Compilation.ClassifyConversion(from, to);
        return conversion.IsReference || conversion.IsUnboxing;
    }

    /// <summary>The given expression with the parentheses a cast is usually written with taken off.</summary>
    private static SyntaxNode Unparenthesized(SyntaxNode given) =>
        given.IsKind(SyntaxKind.ParenthesizedExpression)
            ? Unparenthesized(
                given.ChildNodes()
                    .First()
            )
            : given;
}
