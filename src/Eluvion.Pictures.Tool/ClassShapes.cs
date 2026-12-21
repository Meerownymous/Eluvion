using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The classes of the given names that wear an envelope of Eluvion in the given sources, each as the
/// shapes page draws a class: its name, its interface, what acts, what its constructor takes, its doc, and then its
/// name with its type parameters and its interface with the types it is of. Where the given code of a use case makes
/// the class of types of its own, the class is the one of as many type parameters, written of those types. A chain
/// verified against refusals runs them in a CraftSwitch: it is written of the value before it and of the outcome the
/// refusals answer with. Where classes share a name, the one in the namespace of the given use case is taken, or else the
/// one nearest to it. A name that is no such class, a record or a value, is left out.
/// </summary>
public sealed class ClassShapes(IEnumerable<SyntaxTree> trees, Docs docs)
{
    /// <summary>The classes of the given names, in their order, each once.</summary>
    public JsonArray Of(IEnumerable<string> names) => Of(names, []);

    /// <summary>The classes of the given names, in their order, each once, of the types the given code makes them of.</summary>
    public JsonArray Of(IEnumerable<string> names, IEnumerable<string> code, string useCase = "") =>
        new(
            Shapes(names, code.ToList(), useCase)
                .Select(shape =>
                    new JsonArray(
                        shape.Name,
                        shape.Interface,
                        shape.Pattern,
                        new JsonArray(
                            shape.Takes.Select(taken => (JsonNode)taken)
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

    private List<Shape> Shapes(IEnumerable<string> names, List<string> code, string useCase)
    {
        var declared = trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        ).ToList();
        var home = declared.Where(candidate => candidate.Identifier.Text == useCase)
            .Select(Namespace)
            .FirstOrDefault("");
        // of classes of one name the one in the namespace of the use case first, then the one that shares most of it
        var classes = declared
            .GroupBy(candidate => candidate.Identifier.Text)
            .ToDictionary(
                group => group.Key,
                group =>
                    group.OrderByDescending(candidate =>
                        Shared(
                            Namespace(candidate),
                            home
                        )
                    ).ToList()
            );
        // new CommittedBranch<Post, NoSuchTimeline>(branch): the types the use case makes a class of
        var argumentsOf = code
            .SelectMany(line =>
                CSharpSyntaxTree.ParseText($"_ = {(line.TrimStart().StartsWith('.') ? "x" : "")}{line.Trim()};")
                    .GetRoot()
                    .DescendantNodes()
            ).OfType<ObjectCreationExpressionSyntax>()
            .Select(creation => creation.Type)
            .OfType<GenericNameSyntax>()
            .GroupBy(generic => generic.Identifier.Text)
            .ToDictionary(
                group => group.Key,
                group =>
                    group.First().TypeArgumentList.Arguments
                        .Select(argument => argument.ToString())
                        .ToList()
            );
        var shapes = new List<Shape>();
        foreach (var name in names.Distinct())
        {
            if (!classes.TryGetValue(name, out var named)) continue;
            var arguments = argumentsOf.Where(made => made.Key == name)
                .Select(made => made.Value)
                .ToList();
            var chosen = named.Where(each => arguments.Any(made => Arity(each) == made.Count))
                .Append(named[0])
                .First();
            foreach (var iface in Interface(chosen))
            {
                // each type parameter of the class as the type the use case makes it of
                var of = arguments.SelectMany(made =>
                    chosen.ChildNodes()
                        .OfType<TypeParameterListSyntax>()
                        .Where(parameters => parameters.Parameters.Count == made.Count)
                        .SelectMany(parameters => parameters.Parameters.Select((parameter, i) => (parameter.Identifier.Text, made[i])))
                ).ToDictionary();
                string Closed(string text) =>
                    of.Count == 0 ? text : Regex.Replace(text, $@"\b(?:{string.Join('|', of.Keys)})\b", parameter => of[parameter.Value]);
                shapes.Add(
                    new Shape(
                        name,
                        iface,
                        "1",
                        chosen.ChildNodes()
                            .OfType<ParameterListSyntax>()
                            .SelectMany(parameters => parameters.Parameters)
                            .Select(parameter => $"{parameter.Type} {parameter.Identifier}")
                            .ToList(),
                        docs.Text(name),
                        Closed($"{name}{chosen.TypeParameterList}"),
                        Closed(
                            Typed(chosen, iface)
                        )
                    )
                );
            }
        }
        shapes.AddRange(
            Switch(classes, code, useCase)
        );
        return shapes;
    }

    private static int Arity(ClassDeclarationSyntax declared) =>
        declared.ChildNodes()
            .OfType<TypeParameterListSyntax>()
            .Sum(parameters => parameters.Parameters.Count);

    private static string Namespace(SyntaxNode declared) =>
        declared.AncestorsAndSelf()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .Select(space => space.Name.ToString())
            .FirstOrDefault("");

    // how many parts of the namespace the two share from the start
    private static int Shared(string one, string other) =>
        one.Split('.')
            .Zip(
                other.Split('.')
            ).TakeWhile(pair => pair.First == pair.Second)
            .Count() + (one == other ? 1 : 0);

    // .VerifiedAgainst(new UnknownPost(…), new UnlabelledTag(…)): the CraftSwitch it runs, of the value it sees and
    // of the outcome a refusal answers with, as its CaseEnvelope names them; none where the code verifies nothing
    private IEnumerable<Shape> Switch(Dictionary<string, List<ClassDeclarationSyntax>> classes, List<string> code, string useCase)
    {
        var at = code.FindIndex(line =>
            line.TrimStart()
                .StartsWith(".VerifiedAgainst(")
        );
        var cases = code.Where((_, line) => line == at)
            .SelectMany(Made)
            .SelectMany(made =>
                classes.GetValueOrDefault(made, [])
                    .Take(1)
            ).SelectMany(Bases)
            .OfType<GenericNameSyntax>()
            .Where(generic => generic.Identifier.Text == "CaseEnvelope")
            .Select(envelope =>
                envelope.TypeArgumentList.Arguments.Select(argument => argument.ToString())
                    .ToList()
            ).ToList();
        return cases.Take(1)
            .Select(first =>
                Switch(
                    first[^1],
                    cases.Where(arguments => arguments.Count == 2)
                        .Select(arguments => arguments[0])
                        .Concat(
                            at > 0 ? Yielded(code[at - 1], useCase) : []
                        ).Append("TIn")
                        .First()
                )
            ).ToList();
    }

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
            docs.Text("CraftSwitch"),
            Closed("CraftSwitch<TIn, TOut>"),
            Closed("ICraft<TIn, TOut>")
        );
    }

    // what the step the given code makes yields: the value a seed holds, what a craft turns its value into
    private IEnumerable<string> Yielded(string line, string useCase) =>
        Made(line)
            .Take(1)
            .SelectMany(made =>
                // new Deleted(wish.PostId).AsSeed(): a value as a seed
                line.Contains(".AsSeed()")
                    ? [made]
                    : Shapes([made], [line], useCase)
                        .Take(1)
                        .Select(shape => Regex.Match(shape.TypedInterface, @"^\w+<(.*)>$"))
                        .Where(inner => inner.Success)
                        .Select(inner => Split(inner.Groups[1].Value)[^1])
            );

    // the classes the given code makes in place, by name
    private static IEnumerable<string> Made(string line) =>
        CSharpSyntaxTree.ParseText($"_ = {(line.TrimStart().StartsWith('.') ? "x" : "")}{line.Trim()};")
            .GetRoot()
            .DescendantNodes()
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(creation =>
                new MadeClass()
                    .Of(creation.Type)
            );

    // the type arguments of a list of them, the commas inside a type argument left alone
    private static List<string> Split(string arguments)
    {
        var parts = new List<string>();
        var depth = 0;
        var start = 0;
        for (var i = 0; i < arguments.Length; i++)
            switch (arguments[i])
            {
                case '<' or '(' or '[': depth++; break;
                case '>' or ')' or ']': depth--; break;
                case ',' when depth == 0: parts.Add(arguments[start..i].Trim()); start = i + 1; break;
            }
        parts.Add(arguments[start..].Trim());
        return parts;
    }

    // the types the class is built on
    private static IEnumerable<TypeSyntax> Bases(ClassDeclarationSyntax declared) =>
        declared.ChildNodes()
            .OfType<BaseListSyntax>()
            .SelectMany(list => list.Types)
            .Select(listed => listed.Type);

    // the interface the class is, of the types its envelope is of: CraftEnvelope<Post, Tag> is ICraft<Post, Tag>
    private static string Typed(ClassDeclarationSyntax declared, string iface) =>
        Bases(declared)
            .OfType<GenericNameSyntax>()
            .Where(generic =>
                Enveloped(generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count)
                    .Any()
            ).Select(generic => $"{iface}{generic.TypeArgumentList}")
            .FirstOrDefault(iface);

    // the interface of the envelope the class wears, by the envelope's name and its number of type arguments; none
    // where it wears no envelope
    private static IEnumerable<string> Interface(ClassDeclarationSyntax declared) =>
        Bases(declared)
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
