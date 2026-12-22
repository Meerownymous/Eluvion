using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The named classes that wear an envelope of Eluvion, as the shapes page draws them for the code that makes them.</summary>
public sealed class ShapesDrawing(
    IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
    IMap<string, Doc> docs,
    IEnumerable<string> names,
    IEnumerable<string> code
) : IDrawing
{
    /// <summary>The named classes that wear an envelope of Eluvion, as the shapes page draws them.</summary>
    public ShapesDrawing(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations, IMap<string, Doc> docs, IEnumerable<string> names)
        : this(declarations, docs, names, [])
    { }

    public JsonNode Json() =>
        new JsonArray(
            Shapes(names, code.ToList())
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

    private IEnumerable<Shape> Shapes(IEnumerable<string> names, IReadOnlyList<string> code) =>
        names.AsDistinct()
            .AsMapped(name =>
                // new CommittedBranch<Post, NoSuchTimeline>(branch): the class of what the code makes it of
                code.SelectMany(Creations)
                    .AsMapped(made => made.Type)
                    .OfType<GenericNameSyntax>()
                    .AsFiltered(made => made.Identifier.Text == name)
                    .Concat<SimpleNameSyntax>(
                        [
                            SyntaxFactory.IdentifierName(name)
                        ]
                    ).First()
            ).SelectMany(written => Shapes(written))
            .Concat(
                Switches(code)
            );

    // the class that the given name means, each of its type parameters as what the name makes it of; none where the
    // class wears no envelope
    private IEnumerable<Shape> Shapes(SimpleNameSyntax written)
    {
        var declared = new NearestClassAnswer(declarations)
            .Of(written);
        return Interface(declared)
            .AsMapped(iface =>
                new Shape(
                    written.Identifier.Text,
                    iface,
                    "1",
                    new ClassParameters(declared)
                        .AsMapped(parameter => $"{parameter.Type} {parameter.Identifier}")
                        .ToList(),
                    new DeclarationDoc(declared)
                        .Value()
                        .Txt,
                    Closed($"{written.Identifier}{declared.TypeParameterList}", declared, written),
                    Closed(
                        Typed(declared, iface),
                        declared,
                        written
                    )
                )
            );
    }

    // the text with each type parameter of the class as the argument that the name has for it
    private static string Closed(string text, TypeDeclarationSyntax declared, SimpleNameSyntax written)
    {
        var arguments = declared.ChildNodes()
            .OfType<TypeParameterListSyntax>()
            .AsFiltered(_ => declared.Arity == written.Arity)
            .SelectMany(list => list.Parameters)
            .Zip(
                written.ChildNodes()
                    .OfType<TypeArgumentListSyntax>()
                    .SelectMany(list => list.Arguments),
                (parameter, argument) => (parameter.Identifier.Text, $"{argument}")
            ).ToDictionary();
        return arguments.Count == 0
            ? text
            : Regex.Replace(
                text,
                $@"\b(?:{new Joined("|", arguments.Keys).Str()})\b",
                parameter => arguments[parameter.Value]
            );
    }

    // .VerifiedAgainst(new UnknownPost(…), new UnlabelledTag(…)): the CraftSwitch it runs, of the value it sees and
    // of the outcome a refusal answers with, as its CaseEnvelope names them; none where the code verifies nothing
    private IEnumerable<Shape> Switches(IReadOnlyList<string> code) =>
        code.Index()
            .AsFiltered(line => line.Item.StartsWith(".VerifiedAgainst("))
            .Take(1)
            .SelectMany(line =>
                Switches(
                    Cases(line.Item),
                    code.Take(line.Index)
                )
            );

    // the CraftSwitch of the given cases, each as what its CaseEnvelope is of, behind the given code; none without a case
    private IEnumerable<Shape> Switches(IReadOnlyList<IReadOnlyList<string>> cases, IEnumerable<string> before) =>
        cases.Take(1)
            .AsMapped(first =>
                Switch(
                    first[^1],
                    cases.AsFiltered(arguments => arguments.Count == 2)
                        .AsMapped(arguments => arguments[0])
                        .Concat(
                            before.TakeLast(1)
                                .SelectMany(Yielded)
                        ).Append("TIn")
                        .First()
                )
            );

    // what the CaseEnvelope of each refusal in the given code is of
    private IReadOnlyList<IReadOnlyList<string>> Cases(string line) =>
        Creations(line)
            .AsMapped(made =>
                new NearestClassAnswer(declarations)
                    .Of(made.Type)
            ).SelectMany(declared => new ClassBases(declared))
            .AsMapped(listed => listed.Type)
            .OfType<GenericNameSyntax>()
            .AsFiltered(generic => generic.Identifier.Text == "CaseEnvelope")
            .AsMapped(envelope =>
                envelope.TypeArgumentList.Arguments
                    .AsMapped(argument => $"{argument}")
                    .ToList()
            ).ToList();

    // the CraftSwitch of the given outcome and value
    private Shape Switch(string outcome, string value)
    {
        string Closed(string text) =>
            Regex.Replace(text, @"\b(?:TIn|TOut)\b", parameter => parameter.Value == "TOut" ? outcome : value);
        return new Shape(
            "CraftSwitch",
            "ICraft",
            "1000",
            [
                Closed("IEnumerable<ICraft<TIn, IOptional<TOut>>> cases"),
                Closed("ICraft<TIn, TOut> otherwise")
            ],
            docs["CraftSwitch"].Txt,
            Closed("CraftSwitch<TIn, TOut>"),
            Closed("ICraft<TIn, TOut>")
        );
    }

    // what the step the given code makes yields: the value a seed holds, what a craft turns its value into
    private IEnumerable<string> Yielded(string line) =>
        Creations(line)
            .Take(1)
            .AsMapped(made =>
                new MadeClassAnswer()
                    .Of(made)
            ).SelectMany(made =>
                // new Deleted(wish.PostId).AsSeed(): a value as a seed
                line.Contains(".AsSeed()")
                    ? [made]
                    : Shapes([made], [line])
                        .Take(1)
                        .AsMapped(shape => SyntaxFactory.ParseTypeName(shape.TypedInterface))
                        .OfType<GenericNameSyntax>()
                        .AsMapped(shape => $"{shape.TypeArgumentList.Arguments[^1]}")
            );

    // what the given code makes in place; a call of a chain is read behind an x in the place of its seed
    private static IEnumerable<ObjectCreationExpressionSyntax> Creations(string line) =>
        new SourceNodes<ObjectCreationExpressionSyntax>(
            new ParsedSources([$"_ = {(line.StartsWith('.') ? "x" : "")}{line};"])
        );

    // the interface the class is, of the types its envelope is of: CraftEnvelope<Post, Tag> is ICraft<Post, Tag>
    private static string Typed(TypeDeclarationSyntax declared, string iface) =>
        new ClassBases(declared)
            .AsMapped(listed => listed.Type)
            .OfType<GenericNameSyntax>()
            .AsFiltered(generic =>
                Enveloped(generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count)
                    .Any()
            ).AsMapped(generic => $"{iface}{generic.TypeArgumentList}")
            .FirstOrDefault(iface);

    // the interface of the envelope the class wears, by the envelope's name and its number of type arguments; none
    // where it wears no envelope
    private static IEnumerable<string> Interface(TypeDeclarationSyntax declared) =>
        new ClassBases(declared)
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
