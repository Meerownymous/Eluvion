using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Shapes of the classes that a chain's calls create, except those of Eluvion and those without an envelope.</summary>
public sealed class ShapesDrawing(
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
    IAnswer<IEnumerable<string>> values,
    Compilation eluvion,
    IReadOnlyList<MemberCall> calls,
    IMap<string, Doc> docs
) : DrawingEnvelope(() =>
    new JsonArray(
        calls.TakeLast(1)
            .SelectMany(call => Creations(call.Call))
            .AsFiltered(made => !IsDeclaredByEluvion(classes, eluvion, made.Type))
            .SelectMany(made => EnvelopedShape(classes, made.Type))
            .DistinctBy(shape => shape.Name)
            .Concat(SwitchesOfVerifications(classes, values, calls, docs))
            .AsMapped(shape =>
                new JsonArray(
                    shape.Name,
                    shape.Interface,
                    shape.Pattern,
                    new JsonArray(
                        shape.Takes.AsMapped(taken => (JsonNode)taken)
                            .ToArray()
                    ),
                    shape.Doc,
                    0,
                    1,
                    shape.Typed,
                    shape.TypedInterface
                )
            ).ToArray<JsonNode>()
    )
)
{
    // a class as it appears on the shapes page
    private sealed record Shape(
        string Name,
        string Interface,
        string Pattern,
        IReadOnlyList<string> Takes,
        string Doc,
        string Typed,
        string TypedInterface
    );

    private static bool IsDeclaredByEluvion(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, Compilation eluvion, TypeSyntax written) =>
        classes.Of(written)
            .Any(part => eluvion.ContainsSyntaxTree(part.SyntaxTree));

    private static IEnumerable<Shape> EnvelopedShape(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, TypeSyntax written)
    {
        var parts = classes.Of(written);
        return InterfaceOfClass(parts)
            .AsMapped(iface =>
                ShapeOfClass(
                    new MadeClassAnswer()
                        .Of(written),
                    iface,
                    parts,
                    ArgumentsByParameter(parts, written)
                )
            );
    }

    private static Shape ShapeOfClass(string name, string iface, IReadOnlyList<TypeDeclarationSyntax> parts, Dictionary<string, string> arguments) =>
        new(
            name,
            iface,
            "1",
            new WrittenParameters(parts)
                .AsMapped(parameter => $"{parameter.Written} {parameter.Name}")
                .ToList(),
            new DeclarationDoc(parts)
                .Value()
                .Txt,
            WithArgumentsFilledIn($"{name}{parts[0].TypeParameterList}", arguments),
            WithArgumentsFilledIn(
                InterfaceWithArguments(parts, iface),
                arguments
            )
        );

    private static string WithArgumentsFilledIn(string text, Dictionary<string, string> arguments) =>
        arguments.Count == 0
            ? text
            : Regex.Replace(
                text,
                $@"\b(?:{new Joined("|", arguments.Keys).Str()})\b",
                parameter => arguments[parameter.Value]
            );

    private static Dictionary<string, string> ArgumentsByParameter(IReadOnlyList<TypeDeclarationSyntax> parts, TypeSyntax written) =>
        parts.Take(1)
            .SelectMany(part => part.ChildNodes())
            .OfType<TypeParameterListSyntax>()
            .SelectMany(list => list.Parameters)
            .Zip(
                written.DescendantNodesAndSelf(node => !node.IsKind(SyntaxKind.TypeArgumentList))
                    .OfType<SimpleNameSyntax>()
                    .TakeLast(1)
                    .SelectMany(name => name.ChildNodes())
                    .OfType<TypeArgumentListSyntax>()
                    .SelectMany(list => list.Arguments),
                (parameter, argument) => (parameter.Identifier.Text, $"{argument}")
            ).ToDictionary();

    private static IEnumerable<Shape> SwitchesOfVerifications(
        IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, IAnswer<IEnumerable<string>> values, IReadOnlyList<MemberCall> calls, IMap<string, Doc> docs
    ) =>
        calls.AsFiltered(call => call.Name == "VerifiedAgainst")
            .Take(1)
            .AsMapped(call =>
                CraftSwitchShape(
                    docs,
                    values.Of(call.Call)
                        .Concat(OutcomeOfMadeRefusals(classes, call))
                        .Append("TOut")
                        .First(),
                    values.Of(call.On)
                        .Concat(ValueBeforeVerification(classes, calls))
                        .Append("TIn")
                        .First()
                )
            );

    private static IEnumerable<string> OutcomeOfMadeRefusals(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, MemberCall call) =>
        new HandedExpressions(call)
            .SelectMany(refusal => YieldOfFirstMade(classes, [refusal]))
            .AsMapped(answer => SyntaxFactory.ParseTypeName(answer))
            .OfType<GenericNameSyntax>()
            .AsFiltered(answer => answer.Identifier.Text == "IOptional")
            .AsMapped(answer => $"{answer.TypeArgumentList.Arguments[0]}");

    private static Shape CraftSwitchShape(IMap<string, Doc> docs, string outcome, string value)
    {
        var arguments = new Dictionary<string, string> { ["TIn"] = value, ["TOut"] = outcome };
        return new Shape(
            "CraftSwitch",
            "ICraft",
            "1000",
            [
                WithArgumentsFilledIn("IEnumerable<ICraft<TIn, IOptional<TOut>>> cases", arguments),
                WithArgumentsFilledIn("ICraft<TIn, TOut> otherwise", arguments)
            ],
            docs["CraftSwitch"].Txt,
            WithArgumentsFilledIn("CraftSwitch<TIn, TOut>", arguments),
            WithArgumentsFilledIn("ICraft<TIn, TOut>", arguments)
        );
    }

    private static IEnumerable<string> ValueBeforeVerification(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, IReadOnlyList<MemberCall> calls) =>
        calls.Take(1)
            .AsMapped(call => YieldOfFirstMade(classes, [call.On]))
            .Concat(
                calls.TakeWhile(call => call.Name != "VerifiedAgainst")
                    .SelectMany(call => ValueAfterCall(classes, call))
            ).Last();

    private static IEnumerable<IEnumerable<string>> ValueAfterCall(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, MemberCall call) =>
        call.Name switch
        {
            "Craft" =>
            [
                YieldOfFirstMade(classes, new HandedExpressions(call))
            ],
            "Effect" or "Trigger" or "AtLeast" or "AllAttempted" or "Reversible" or "Settled" => [],
            _ => [[]]
        };

    private static IEnumerable<string> YieldOfFirstMade(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, IEnumerable<ExpressionSyntax> steps) =>
        steps.OfType<ObjectCreationExpressionSyntax>()
            .Take(1)
            .SelectMany(made =>
                GenericEluvionEnvelope(classes.Of(made.Type))
                    .AsMapped(envelope =>
                        WithArgumentsFilledIn(
                            LastArgument(envelope),
                            ArgumentsByParameter(
                                classes.Of(made.Type),
                                made.Type
                            )
                        )
                    )
            );

    private static string LastArgument(GenericNameSyntax envelope) =>
        $"{envelope.TypeArgumentList.Arguments[^1]}";

    private static IEnumerable<ObjectCreationExpressionSyntax> Creations(SyntaxNode code) =>
        code.DescendantNodesAndSelf()
            .OfType<ObjectCreationExpressionSyntax>();

    private static string InterfaceWithArguments(IEnumerable<TypeDeclarationSyntax> parts, string iface) =>
        GenericEluvionEnvelope(parts)
            .AsMapped(envelope => $"{iface}{envelope.TypeArgumentList}")
            .FirstOrDefault(iface);

    private static IEnumerable<GenericNameSyntax> GenericEluvionEnvelope(IEnumerable<TypeDeclarationSyntax> parts) =>
        new ClassBases(parts)
            .AsMapped(listed => listed.Type)
            .OfType<GenericNameSyntax>()
            .AsFiltered(generic =>
                InterfaceOfEnvelope(generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count)
                    .Any()
            ).Take(1);

    private static IEnumerable<string> InterfaceOfClass(IEnumerable<TypeDeclarationSyntax> parts) =>
        new ClassBases(parts)
            .AsMapped(listed => listed.Type)
            .OfType<SimpleNameSyntax>()
            .SelectMany(envelope => InterfaceOfEnvelope(envelope.Identifier.Text, envelope.Arity))
            .Take(1);

    private static IEnumerable<string> InterfaceOfEnvelope(string envelope, int arity) =>
        (envelope, arity) switch
        {
            ("SeedEnvelope", 1) => ["ISeed"],
            ("CraftEnvelope", 2) => ["ICraft"],
            ("EffectEnvelope", 1) => ["IEffect"],
            ("TriggerEnvelope", 0) => ["ITrigger"],
            ("FlowEnvelope", 1) => ["IFlow"],
            _ => []
        };
}
