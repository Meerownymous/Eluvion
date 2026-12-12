using System.Text.Json.Nodes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The classes of the given names that wear an envelope of Eluvion in the given sources, each as the
/// shapes page draws a class: its name, its interface, what acts, what its constructor takes, its doc, and then its
/// name with its type parameters and its interface with the types it is of.
/// A name that is no such class, a record or a value, is left out.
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

    /// <summary>The classes of the given names, in their order, each once.</summary>
    public JsonArray Of(IEnumerable<string> names)
    {
        var classes = trees.SelectMany(tree => tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
            .GroupBy(type => type.Identifier.Text)
            .ToDictionary(group => group.Key, group => group.First());
        var shapes = new JsonArray();
        foreach (var name in names.Distinct())
            if (classes.TryGetValue(name, out var type) && Interface(type) is { } iface)
                shapes.Add(new JsonArray(
                    name,
                    iface,
                    "1",
                    new JsonArray((type.ParameterList?.Parameters ?? []).Select(parameter => (JsonNode)$"{parameter.Type} {parameter.Identifier}").ToArray()),
                    (string?)docs.Of(name)["txt"] ?? "",
                    0,
                    1,
                    $"{name}{type.TypeParameterList}",
                    Typed(type, iface)
                ));
        return shapes;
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
