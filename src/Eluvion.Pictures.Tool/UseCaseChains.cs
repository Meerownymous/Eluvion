using System.Text.Json.Nodes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// Every use case in the given sources, by the name of its class: a class whose primary constructor
/// hands a chain to SeedEnvelope. Each use case is its rings, from the seed outwards, each ring
/// described by the given docs.
/// </summary>
public sealed class UseCaseChains(IEnumerable<SyntaxTree> trees, Docs docs)
{
    /// <summary>Every use case, by the name of its class.</summary>
    public IReadOnlyDictionary<string, JsonObject> All() =>
        trees.SelectMany(tree => tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
            .Select(type => (type.Identifier.Text, Chain: Handed(type)))
            .Where(useCase => useCase.Chain is not null)
            .GroupBy(useCase => useCase.Text)
            .ToDictionary(group => group.Key, group => Rings(group.First().Chain!));

    // the chain the primary constructor hands to SeedEnvelope, its await and its Yield left off
    private static ExpressionSyntax? Handed(ClassDeclarationSyntax type) =>
        type.BaseList?.Types
            .OfType<PrimaryConstructorBaseTypeSyntax>()
            .Where(baseType => baseType.Type is GenericNameSyntax { Identifier.Text: "SeedEnvelope" })
            .Select(baseType => baseType.ArgumentList.Arguments.FirstOrDefault()?.Expression)
            .Select(Unwrapped)
            .FirstOrDefault(chain => chain is InvocationExpressionSyntax);

    private static ExpressionSyntax? Unwrapped(ExpressionSyntax? expression) => expression switch
    {
        LambdaExpressionSyntax { ExpressionBody: { } body } => Unwrapped(body),
        AwaitExpressionSyntax awaited => Unwrapped(awaited.Expression),
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "Yield" } access } => access.Expression,
        _ => expression
    };

    private JsonObject Rings(ExpressionSyntax chain)
    {
        var steps = new List<(string Name, InvocationExpressionSyntax Call)>();
        var head = chain;
        while (head is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access } call
               && access.Name.Identifier.Text != "AsSeed")
        {
            steps.Insert(0, (access.Name.Identifier.Text, call));
            head = access.Expression;
        }
        var asSeed = head is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "AsSeed" } };
        var seedName = head switch
        {
            BaseObjectCreationExpressionSyntax made => Named(made),
            InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax value } => value.Expression.ToString(),
            _ => head.ToString()
        };
        var rings = new JsonArray { Ring(seedName, "seed", "await " + Docs.Flat(head.ToString()), asSeed ? ".AsSeed()" : seedName) };
        var section = new JsonArray();
        foreach (var (name, call) in steps)
        {
            var args = call.ArgumentList.Arguments.Select(argument => argument.Expression).ToList();
            var code = Docs.Flat($".{((MemberAccessExpressionSyntax)call.Expression).Name}{call.ArgumentList}");
            var ring = name switch
            {
                "Craft" => Ring(Named(args[0]), "craft", code),
                "Effect" => Ring(Named(args[0]), "effect", code),
                "Trigger" => Ring(Named(args[0]), "trigger", code),
                "Spread" or "Drained" or "Matching" => Ring(name, "flow", code),
                // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
                "VerifiedAgainst" => Ring(name, "craft", code, step: "CraftSwitch"),
                "AtLeast" => Ring("AtLeast", "effect", code),
                _ => null
            };
            if (name == "Effect" && args.Count > 1)
            {
                ring!["back"] = Named(args[1]);
                if (docs.Of(Named(args[1])) is { Count: > 0 } back) ring["bdoc"] = back;
            }
            if (name == "AtLeast") ring!["br"] = new JsonArray(args.Skip(1).Select(arg => (JsonNode)Named(arg)).ToArray());
            if (name is "Reversible" or "Settled")
            {
                rings[^1]!["after"] = code;
                section.Add(name == "Reversible" ? rings.Count : rings.Count - 1);
            }
            if (ring is not null) rings.Add(ring);
        }
        var useCase = new JsonObject { ["s"] = rings };
        // every class the chain makes, from the seed outwards, refusals and values included
        useCase["uses"] = new JsonArray(
            chain.DescendantNodesAndSelf().OfType<ObjectCreationExpressionSyntax>()
                .Select(made => (JsonNode)Named((ExpressionSyntax)made))
                .Distinct()
                .ToArray()
        );
        if (section.Count > 0) useCase["sec"] = section;
        return useCase;
    }

    private JsonObject Ring(string name, string kind, string code, string described = "", string step = "")
    {
        var ring = new JsonObject { ["n"] = name, ["k"] = kind, ["c"] = code };
        if (step.Length > 0) ring["step"] = step;
        if (docs.Of(described.Length > 0 ? described : name) is { Count: > 0 } doc) ring["doc"] = doc;
        return ring;
    }

    // the class a step is made of, where it is made in place
    private static string Named(ExpressionSyntax expression) => expression switch
    {
        ObjectCreationExpressionSyntax { Type: GenericNameSyntax generic } => generic.Identifier.Text,
        ObjectCreationExpressionSyntax { Type: QualifiedNameSyntax qualified } => qualified.Right.Identifier.Text,
        ObjectCreationExpressionSyntax made => made.Type.ToString(),
        _ => expression.ToString()
    };

    private static string Named(BaseObjectCreationExpressionSyntax made) =>
        made is ObjectCreationExpressionSyntax created ? Named((ExpressionSyntax)created) : made.ToString();
}
