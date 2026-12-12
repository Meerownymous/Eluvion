using System.Text.Json.Nodes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// Every use case in the given sources, by the name of its class: a class whose primary constructor
/// hands a chain to SeedEnvelope. Each use case is its rings, from the seed outwards, each ring
/// described by the given docs, and by what it takes from outside the use case, where an outside is given.
/// </summary>
public sealed class UseCaseChains(IEnumerable<SyntaxTree> trees, Docs docs, Outside? outside = null)
{
    /// <summary>Every use case, by the name of its class.</summary>
    public IReadOnlyDictionary<string, JsonObject> All() =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        )
            .Select(type => (type.Identifier.Text, Type: type, Chain: Handed(type)))
            .Where(useCase => useCase.Chain is not null)
            .GroupBy(useCase => useCase.Text)
            .ToDictionary(
                group => group.Key,
                group =>
                    Yields(
                        Rings(
                            group.First().Chain!,
                            Parameters(group.First().Type),
                            Outside.Namespace(group.First().Type)
                        ),
                        group.First().Type
                    )
            );

    // the use case with every value it can yield: the cases of the union it hands out, or its one type
    private static JsonObject Yields(JsonObject useCase, ClassDeclarationSyntax type)
    {
        var yielded = type.BaseList?.Types
            .OfType<PrimaryConstructorBaseTypeSyntax>()
            .Select(baseType => baseType.Type)
            .OfType<GenericNameSyntax>()
            .FirstOrDefault(generic => generic.Identifier.Text == "SeedEnvelope")?
            .TypeArgumentList.Arguments
                .FirstOrDefault();
        if (yielded is null) return useCase;
        var cases = yielded is GenericNameSyntax { Identifier.Text: "OneOf" } union ? union.TypeArgumentList.Arguments.ToList() : [yielded];
        useCase["yields"] = new JsonArray(
            cases.Select(each => (JsonNode)Written(each))
                .ToArray()
        );
        return useCase;
    }

    // a type as a picture writes it: a list as what it holds, Comment[], another generic type with what it is of
    private static readonly HashSet<string> LISTS = ["IReadOnlyList", "IReadOnlyCollection", "IEnumerable", "IList", "List", "ICollection"];

    private static string Written(TypeSyntax type) => type switch
    {
        GenericNameSyntax generic when LISTS.Contains(generic.Identifier.Text) => $"{Written(generic.TypeArgumentList.Arguments[0])}[]",
        GenericNameSyntax generic => $"{generic.Identifier.Text}<{string.Join(", ", generic.TypeArgumentList.Arguments.Select(Written))}>",
        QualifiedNameSyntax qualified => Written(qualified.Right),
        _ => type.ToString()
    };

    // the parameters of the use case's constructor, by name, each with its type
    private static Dictionary<string, string> Parameters(ClassDeclarationSyntax type) =>
        (type.ParameterList?.Parameters ?? [])
            .Where(parameter => parameter.Type is not null)
            .ToDictionary(parameter => parameter.Identifier.Text, parameter => parameter.Type!.ToString());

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

    private JsonObject Rings(ExpressionSyntax chain, IReadOnlyDictionary<string, string> parameters, string home)
    {
        var steps = new List<(string Name, InvocationExpressionSyntax Call)>();
        var head = chain;
        while (head is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access } call
               && access.Name.Identifier.Text != "AsSeed"
        )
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
        var rings = new JsonArray { Touching(
            Ring(
                seedName,
                "seed",
                "await " + Docs.Laid(head),
                asSeed ? ".AsSeed()" : seedName
            ),
            [head],
            parameters,
            home
        ) };
        if (outside?.Built(head, home) is { Count: > 0 } built) rings[0]!["parts"] = built;
        var section = new JsonArray();
        foreach (var (name, call) in steps)
        {
            var args = call.ArgumentList.Arguments.Select(argument => argument.Expression)
                .ToList();
            // the call as the source lays it out, from its "." on
            var code = Docs.Laid(
                call,
                ((MemberAccessExpressionSyntax)call.Expression).OperatorToken
            );
            var ring = name switch
            {
                "Craft" => Ring(
                    Named(args[0]),
                    "craft",
                    code
                ),
                "Effect" => Ring(
                    Named(args[0]),
                    "effect",
                    code
                ),
                "Trigger" => Ring(
                    Named(args[0]),
                    "trigger",
                    code
                ),
                "Spread" or "Drained" or "Matching" => Ring(name, "flow", code),
                // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
                "VerifiedAgainst" => Ring(name, "craft", code, step: "CraftSwitch"),
                "AtLeast" => Ring("AtLeast", "effect", code),
                _ => null
            };
            if (name == "Effect" && args.Count > 1)
            {
                ring!["back"] = Named(args[1]);
                if (docs.Of(
                    Named(args[1])
                ) is { Count: > 0 } back
                ) ring["bdoc"] = back;
            }
            if (name == "VerifiedAgainst" && outside is not null) ring!["if"] = outside.Conditions(args, home);
            if (name == "AtLeast") ring!["br"] = new JsonArray(
                args.Skip(1)
                    .Select(arg => (JsonNode)Named(arg))
                    .ToArray()
            );
            if (name is "Reversible" or "Settled")
            {
                rings[^1]!["after"] = code;
                section.Add(name == "Reversible" ? rings.Count : rings.Count - 1);
            }
            if (ring is not null) rings.Add(
                Touching(ring, args, parameters, home)
            );
        }
        var useCase = new JsonObject { ["s"] = rings };
        // every class the chain makes, from the seed outwards, refusals and values included
        useCase["uses"] = new JsonArray(
            chain.DescendantNodesAndSelf()
                .OfType<ObjectCreationExpressionSyntax>()
                .Select(made => (JsonNode)Named((ExpressionSyntax)made))
                .Distinct()
                .ToArray()
        );
        if (section.Count > 0) useCase["sec"] = section;
        return useCase;
    }

    // the ring, with what the given expressions it is made of take from outside the use case
    private JsonObject Touching(JsonObject ring, IEnumerable<ExpressionSyntax> made, IReadOnlyDictionary<string, string> parameters, string home)
    {
        if (outside?.Of(made, parameters, home) is { Count: > 0 } touches) ring["src"] = touches;
        return ring;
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
