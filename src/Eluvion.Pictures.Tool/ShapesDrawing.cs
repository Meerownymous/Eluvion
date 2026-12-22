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
            Shapes()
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

    // the shape of each class that the chain makes, from the seed outwards, the first of several of one name
    private IEnumerable<Shape> Shapes() =>
        calls.TakeLast(1)
            .SelectMany(call => Creations(call.Call))
            .AsFiltered(made => !IsOfEluvion(made.Type))
            .SelectMany(made => Shapes(made.Type))
            .DistinctBy(shape => shape.Name)
            .Concat(
                Switches()
            );

    // whether the name means a class that Eluvion itself declares, a pure helper such as Validated
    private bool IsOfEluvion(TypeSyntax written) =>
        classes.Of(written)
            .Any(part => eluvion.ContainsSyntaxTree(part.SyntaxTree));

    // the class that the given name means, each of its type parameters as what the name makes it of; none where the
    // class wears no envelope
    private IEnumerable<Shape> Shapes(TypeSyntax written)
    {
        var parts = classes.Of(written);
        return Interface(parts)
            .AsMapped(iface =>
                Shaped(
                    new MadeClassAnswer()
                        .Of(written),
                    iface,
                    parts,
                    Arguments(parts, written)
                )
            );
    }

    // the class of the given parts under its name, of the given arguments
    private static Shape Shaped(string name, string iface, IReadOnlyList<TypeDeclarationSyntax> parts, Dictionary<string, string> arguments) =>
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
            Closed($"{name}{parts[0].TypeParameterList}", arguments),
            Closed(
                Typed(parts, iface),
                arguments
            )
        );

    // the text with each type parameter as its argument
    private static string Closed(string text, Dictionary<string, string> arguments) =>
        arguments.Count == 0
            ? text
            : Regex.Replace(
                text,
                $@"\b(?:{new Joined("|", arguments.Keys).Str()})\b",
                parameter => arguments[parameter.Value]
            );

    // the arguments that the name has for the type parameters of the class; none where it has none
    private static Dictionary<string, string> Arguments(IReadOnlyList<TypeDeclarationSyntax> parts, TypeSyntax written) =>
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

    // .VerifiedAgainst(new UnknownPost(…), new UnlabelledTag(…)): the CraftSwitch it runs, of the value it sees and
    // of the outcome that its refusals answer with, each open where nothing tells it; none where the chain verifies
    // nothing
    private IEnumerable<Shape> Switches() =>
        calls.AsFiltered(call => call.Name == "VerifiedAgainst")
            .Take(1)
            .AsMapped(call =>
                Switch(
                    values.Of(call.Call)
                        .Concat(
                            NamedOutcome(call)
                        ).Append("TOut")
                        .First(),
                    values.Of(call.On)
                        .Concat(
                            NamedValue()
                        ).Append("TIn")
                        .First()
                )
            );

    // the outcome that the refusals handed to the call answer with, by the first one made in place whose class tells
    // it, for a chain that the compiler cannot follow: a refusal yields an IOptional of it
    private IEnumerable<string> NamedOutcome(MemberCall call) =>
        new HandedExpressions(call)
            .SelectMany(refusal => Yielded([refusal]))
            .AsMapped(answer => SyntaxFactory.ParseTypeName(answer))
            .OfType<GenericNameSyntax>()
            .AsFiltered(answer => answer.Identifier.Text == "IOptional")
            .AsMapped(answer => $"{answer.TypeArgumentList.Arguments[0]}");

    // the CraftSwitch of the given outcome and value
    private Shape Switch(string outcome, string value)
    {
        var arguments = new Dictionary<string, string> { ["TIn"] = value, ["TOut"] = outcome };
        return new Shape(
            "CraftSwitch",
            "ICraft",
            "1000",
            [
                Closed("IEnumerable<ICraft<TIn, IOptional<TOut>>> cases", arguments),
                Closed("ICraft<TIn, TOut> otherwise", arguments)
            ],
            docs["CraftSwitch"].Txt,
            Closed("CraftSwitch<TIn, TOut>", arguments),
            Closed("ICraft<TIn, TOut>", arguments)
        );
    }

    // the value ahead of VerifiedAgainst by the steps that the chain makes in place, for a chain that the compiler
    // cannot follow, such as one through a package the tool lacks; none where they leave it open
    private IEnumerable<string> NamedValue() =>
        calls.Take(1)
            .AsMapped(call => Yielded([call.On]))
            .Concat(
                calls.TakeWhile(call => call.Name != "VerifiedAgainst")
                    .SelectMany(Left)
            ).Last();

    // the value that the call leaves behind it, open where it may be another one; none where the value travels on
    private IEnumerable<IEnumerable<string>> Left(MemberCall call) =>
        call.Name switch
        {
            "Craft" =>
            [
                Yielded(
                    new HandedExpressions(call)
                )
            ],
            "Effect" or "Trigger" or "AtLeast" or "Reversible" or "Settled" => [],
            _ => [[]]
        };

    // what the first step that is made among the given expressions yields: what a craft turns its value into
    private IEnumerable<string> Yielded(IEnumerable<ExpressionSyntax> steps) =>
        steps.OfType<ObjectCreationExpressionSyntax>()
            .Take(1)
            .SelectMany(made =>
                Envelope(
                    classes.Of(made.Type)
                ).AsMapped(envelope =>
                    Closed(
                        Yielded(envelope),
                        Arguments(
                            classes.Of(made.Type),
                            made.Type
                        )
                    )
                )
            );

    // what a step in the given envelope yields: CaseEnvelope<Post, Stale> an IOptional<Stale>
    private static string Yielded(GenericNameSyntax envelope) =>
        envelope.Identifier.Text == "CaseEnvelope"
            ? $"IOptional<{envelope.TypeArgumentList.Arguments[^1]}>"
            : $"{envelope.TypeArgumentList.Arguments[^1]}";

    // what the given code makes in place
    private static IEnumerable<ObjectCreationExpressionSyntax> Creations(SyntaxNode code) =>
        code.DescendantNodesAndSelf()
            .OfType<ObjectCreationExpressionSyntax>();

    // the interface the class is, of the types its envelope is of: CraftEnvelope<Post, Tag> is ICraft<Post, Tag>
    private static string Typed(IEnumerable<TypeDeclarationSyntax> parts, string iface) =>
        Envelope(parts)
            .AsMapped(envelope => $"{iface}{envelope.TypeArgumentList}")
            .FirstOrDefault(iface);

    // the envelope of Eluvion that the class wears, with what it is of; none where it wears none or one of nothing
    private static IEnumerable<GenericNameSyntax> Envelope(IEnumerable<TypeDeclarationSyntax> parts) =>
        new ClassBases(parts)
            .AsMapped(listed => listed.Type)
            .OfType<GenericNameSyntax>()
            .AsFiltered(generic =>
                Enveloped(generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count)
                    .Any()
            ).Take(1);

    // the interface of the envelope the class wears, by the envelope's name and its number of type arguments; none
    // where it wears no envelope
    private static IEnumerable<string> Interface(IEnumerable<TypeDeclarationSyntax> parts) =>
        new ClassBases(parts)
            .AsMapped(listed => listed.Type)
            .OfType<SimpleNameSyntax>()
            .SelectMany(envelope => Enveloped(envelope.Identifier.Text, envelope.Arity))
            .Take(1);

    // the interface of Eluvion that the envelope of the given name and number of type arguments wears; none where it is
    // no envelope of Eluvion
    private static IEnumerable<string> Enveloped(string envelope, int arity) =>
        (envelope, arity) switch
        {
            ("SeedEnvelope", 1) or ("CaseEnvelope", 1) => ["ISeed"],
            ("CraftEnvelope", 2) or ("CaseEnvelope", 2) => ["ICraft"],
            ("EffectEnvelope", 1) => ["IEffect"],
            ("TriggerEnvelope", 0) => ["ITrigger"],
            ("FlowEnvelope", 1) => ["IFlow"],
            _ => []
        };
}
