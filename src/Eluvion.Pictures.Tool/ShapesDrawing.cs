using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The shapes of the classes that the given calls of a chain make, those of Eluvion and those without an envelope left out.</summary>
public sealed class ShapesDrawing(
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
    IAnswer<IEnumerable<string>> values,
    Compilation eluvion,
    IReadOnlyList<MemberCall> calls,
    IMap<string, Doc> docs
) : IDrawing
{
    public JsonNode Json() =>
        new JsonArray(
            ShapesFromSeedOutwards()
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
        );

    // a class as the shapes page draws it
    private sealed record Shape(
        string Name,
        string Interface,
        string Pattern,
        IReadOnlyList<string> Takes,
        string Doc,
        string Typed,
        string TypedInterface
    );

    private IEnumerable<Shape> ShapesFromSeedOutwards() =>
        calls.TakeLast(1)
            .SelectMany(call => Creations(call.Call))
            .AsFiltered(made => !IsDeclaredByEluvion(made.Type))
            .SelectMany(made => EnvelopedShape(made.Type))
            .DistinctBy(shape => shape.Name)
            .Concat(
                SwitchesOfVerifications()
            );

    private bool IsDeclaredByEluvion(TypeSyntax written) =>
        classes.Of(written)
            .Any(part => eluvion.ContainsSyntaxTree(part.SyntaxTree));

    private IEnumerable<Shape> EnvelopedShape(TypeSyntax written)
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
                WithEnvelopeArguments(parts, iface),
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
                // the arguments of the last part of the name, for App.Box<T>.Wish<Tag> is a Wish
                written.DescendantNodesAndSelf(node => !node.IsKind(SyntaxKind.TypeArgumentList))
                    .OfType<SimpleNameSyntax>()
                    .TakeLast(1)
                    .SelectMany(name => name.ChildNodes())
                    .OfType<TypeArgumentListSyntax>()
                    .SelectMany(list => list.Arguments),
                (parameter, argument) => (parameter.Identifier.Text, $"{argument}")
            ).ToDictionary();

    private IEnumerable<Shape> SwitchesOfVerifications() =>
        calls.AsFiltered(call => call.Name == "VerifiedAgainst")
            .Take(1)
            .AsMapped(call =>
                CraftSwitchShape(
                    values.Of(call.Call)
                        .Concat(
                            OutcomeOfMadeRefusals(call)
                        ).Append("TOut")
                        .First(),
                    values.Of(call.On)
                        .Concat(
                            ValueAheadOfVerification()
                        ).Append("TIn")
                        .First()
                )
            );

    private IEnumerable<string> OutcomeOfMadeRefusals(MemberCall call) =>
        // The compiler cannot follow every chain, so the first refusal made in place tells it.
        new HandedExpressions(call)
            .SelectMany(refusal => YieldOfFirstMade([refusal]))
            .AsMapped(answer => SyntaxFactory.ParseTypeName(answer))
            .OfType<GenericNameSyntax>()
            .AsFiltered(answer => answer.Identifier.Text == "IOptional")
            .AsMapped(answer => $"{answer.TypeArgumentList.Arguments[0]}");

    private Shape CraftSwitchShape(string outcome, string value)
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

    private IEnumerable<string> ValueAheadOfVerification() =>
        // The compiler cannot follow every chain, such as one through a package the tool lacks.
        calls.Take(1)
            .AsMapped(call => YieldOfFirstMade([call.On]))
            .Concat(
                calls.TakeWhile(call => call.Name != "VerifiedAgainst")
                    .SelectMany(ValueBehindCall)
            ).Last();

    private IEnumerable<IEnumerable<string>> ValueBehindCall(MemberCall call) =>
        // No value where it travels on unchanged, and an empty one where the call may change it.
        call.Name switch
        {
            "Craft" =>
            [
                YieldOfFirstMade(
                    new HandedExpressions(call)
                )
            ],
            "Effect" or "Trigger" or "AtLeast" or "Reversible" or "Settled" => [],
            _ => [[]]
        };

    private IEnumerable<string> YieldOfFirstMade(IEnumerable<ExpressionSyntax> steps) =>
        steps.OfType<ObjectCreationExpressionSyntax>()
            .Take(1)
            .SelectMany(made =>
                GenericEluvionEnvelope(
                    classes.Of(made.Type)
                ).AsMapped(envelope =>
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
        // CraftEnvelope<Post, Tag> yields a Tag.
        $"{envelope.TypeArgumentList.Arguments[^1]}";

    private static IEnumerable<ObjectCreationExpressionSyntax> Creations(SyntaxNode code) =>
        code.DescendantNodesAndSelf()
            .OfType<ObjectCreationExpressionSyntax>();

    private static string WithEnvelopeArguments(IEnumerable<TypeDeclarationSyntax> parts, string iface) =>
        // CraftEnvelope<Post, Tag> makes ICraft an ICraft<Post, Tag>.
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
