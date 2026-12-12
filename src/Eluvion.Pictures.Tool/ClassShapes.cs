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
    private static readonly Dictionary<(string, int), string> INTERFACES = new()
    {
        [("SeedEnvelope", 1)] = "ISeed",
        [("CraftEnvelope", 2)] = "ICraft",
        [("EffectEnvelope", 1)] = "IEffect",
        [("TriggerEnvelope", 0)] = "ITrigger",
        [("FlowEnvelope", 1)] = "IFlow",
        [("CaseEnvelope", 1)] = "ISeed",
        [("CaseEnvelope", 2)] = "ICraft"
    };

    /// <summary>The classes of the given names, in their order, each once, of the types the given code makes them of.</summary>
    public JsonArray Of(IEnumerable<string> names, IEnumerable<string>? code = null, string useCase = "")
    {
        var declared = trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        )
            .ToList();
        var home = declared.FirstOrDefault(type => type.Identifier.Text == useCase) is { } made ? Namespace(made) : "";
        // of classes of one name the one in the namespace of the use case first, then the one that shares most of it
        var classes = declared
            .GroupBy(type => type.Identifier.Text)
            .ToDictionary(
                group => group.Key,
                group =>
                    group.OrderByDescending(type =>
                        Shared(
                            Namespace(type),
                            home
                        )
                    )
                        .ToList()
            );
        // new CommittedBranch<Post, NoSuchTimeline>(branch): the types the use case makes a class of
        var typesOf = (code ?? [])
            .SelectMany(line =>
                CSharpSyntaxTree.ParseText($"_ = {(line.TrimStart().StartsWith('.') ? "x" : "")}{line.Trim()};")
                    .GetRoot()
                    .DescendantNodes()
            )
            .OfType<ObjectCreationExpressionSyntax>()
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
        var shapes = new JsonArray();
        foreach (var name in names.Distinct())
        {
            if (!classes.TryGetValue(name, out var named)) continue;
            var types = typesOf.GetValueOrDefault(name);
            var type = named.FirstOrDefault(each => types is not null && (each.TypeParameterList?.Parameters.Count ?? 0) == types.Count) ?? named[0];
            if (Interface(type) is { } iface)
            {
                // each type parameter of the class as the type the use case makes it of
                var of = types is not null && type.TypeParameterList is { } parameters && parameters.Parameters.Count == types.Count
                    ? parameters.Parameters.Select((parameter, i) => (parameter.Identifier.Text, types[i]))
                        .ToDictionary()
                    : [];
                string Closed(string text) =>
                    of.Count == 0 ? text : Regex.Replace(text, $@"\b(?:{string.Join('|', of.Keys)})\b", parameter => of[parameter.Value]);
                shapes.Add(
                    new JsonArray(
                        name,
                        iface,
                        "1",
                        new JsonArray(
                            (type.ParameterList?.Parameters ?? []).Select(parameter => (JsonNode)$"{parameter.Type} {parameter.Identifier}").ToArray()
                        ),
                        (string?)docs.Of(name)["txt"] ?? "",
                        0,
                        1,
                        Closed($"{name}{type.TypeParameterList}"),
                        Closed(
                            Typed(type, iface)
                        )
                    )
                );
            }
        }
        if (Switch(classes, (code ?? []).ToList(), useCase) is { } switched) shapes.Add(switched);
        return shapes;
    }

    private static string Namespace(SyntaxNode type) =>
        type.FirstAncestorOrSelf<BaseNamespaceDeclarationSyntax>()?.Name
            .ToString() ?? "";

    // how many parts of the namespace the two share from the start
    private static int Shared(string one, string other) =>
        one.Split('.')
            .Zip(
                other.Split('.')
            )
            .TakeWhile(pair => pair.First == pair.Second)
            .Count() + (one == other ? 1 : 0);

    // .VerifiedAgainst(new UnknownPost(…), new UnlabelledTag(…)): the CraftSwitch it runs, of the value it sees and
    // of the outcome a refusal answers with, as its CaseEnvelope names them
    private JsonArray? Switch(Dictionary<string, List<ClassDeclarationSyntax>> classes, List<string> code, string useCase)
    {
        var at = code.FindIndex(line =>
            line.TrimStart()
                .StartsWith(".VerifiedAgainst(")
        );
        if (at < 0) return null;
        var cases = Made(code[at])
            .Select(made => classes.GetValueOrDefault(made.Name)?.First().BaseList?.Types
                .Select(baseType => baseType.Type)
                .OfType<GenericNameSyntax>()
                .FirstOrDefault(generic => generic.Identifier.Text == "CaseEnvelope")
            )
            .OfType<GenericNameSyntax>()
            .Select(envelope =>
                envelope.TypeArgumentList.Arguments.Select(argument => argument.ToString())
                    .ToList()
            )
            .ToList();
        if (cases.Count == 0) return null;
        var outcome = cases[0][^1];
        var value = cases.FirstOrDefault(types => types.Count == 2)?[0] ?? (at > 0 ? Yielded(code[at - 1], useCase) : null);
        string Closed(string text) =>
            Regex.Replace(text, @"\b(?:TIn|TOut)\b", parameter => parameter.Value == "TOut" ? outcome : value ?? parameter.Value);
        return new JsonArray(
            "CraftSwitch",
            "ICraft",
            "1000",
            new JsonArray(
                Closed("IEnumerable<ICraft<TIn, IOptional<TOut>>> cases"),
                Closed("ICraft<TIn, TOut> otherwise")
            ),
            (string?)docs.Of("CraftSwitch")["txt"] ?? "",
            0,
            1,
            Closed("CraftSwitch<TIn, TOut>"),
            Closed("ICraft<TIn, TOut>")
        );
    }

    // what the step the given code makes yields: the value a seed holds, what a craft turns its value into
    private string? Yielded(string line, string useCase)
    {
        var made = Made(line)
            .FirstOrDefault();
        if (made.Name is null) return null;
        // new Deleted(wish.PostId).AsSeed(): a value as a seed
        if (line.Contains(".AsSeed()")) return made.Name;
        return Of([made.Name], [line], useCase) is [JsonArray shape, ..]
               && (string?)shape[8] is { } iface
               && Regex.Match(iface, @"^\w+<(.*)>$") is { Success: true } inner
            ? Split(inner.Groups[1].Value)[^1]
            : null;
    }

    private static IEnumerable<(string Name, int Arity)> Made(string line) =>
        CSharpSyntaxTree.ParseText($"_ = {(line.TrimStart().StartsWith('.') ? "x" : "")}{line.Trim()};")
            .GetRoot()
            .DescendantNodes()
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(creation => creation.Type switch
            {
                GenericNameSyntax generic => (generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count),
                IdentifierNameSyntax plain => (plain.Identifier.Text, 0),
                var other => (other.ToString(), 0)
            });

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

    // the interface the class is, of the types its envelope is of: CraftEnvelope<Post, Tag> is ICraft<Post, Tag>
    private static string Typed(ClassDeclarationSyntax type, string iface) =>
        type.BaseList!.Types
            .Select(baseType => baseType.Type)
            .OfType<GenericNameSyntax>()
            .Where(generic => INTERFACES.ContainsKey((generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count)))
            .Select(generic => $"{iface}{generic.TypeArgumentList}")
            .FirstOrDefault(iface);

    // the interface of the envelope the class wears, by the envelope's name and its number of type arguments
    private static string? Interface(ClassDeclarationSyntax type) =>
        type.BaseList?.Types
            .Select(baseType => baseType.Type switch
            {
                GenericNameSyntax generic => (generic.Identifier.Text, generic.TypeArgumentList.Arguments.Count),
                IdentifierNameSyntax plain => (plain.Identifier.Text, 0),
                _ => ("", 0)
            })
            .Select(envelope => INTERFACES.GetValueOrDefault(envelope))
            .FirstOrDefault(iface => iface is not null);
}
