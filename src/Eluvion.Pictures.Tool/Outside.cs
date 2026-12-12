using System.Text.Json.Nodes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// What a ring takes from outside its use case: each parameter of the use case that reaches it, and what it does
/// with it, read from the classes in the given sources. A ring reads, stages or commits the memory, or takes a value,
/// such as the wish of the one who calls.
/// </summary>
public sealed class Outside(IEnumerable<SyntaxTree> trees)
{
    private static readonly HashSet<string> MEMORY = ["IRecall", "IBranch", "IMemory", "IBranches"];

    // what a call on the memory does, by the name of the method; any other call reads
    private static readonly Dictionary<string, string> DEEDS = new()
    {
        ["Save"] = "stages", ["Delete"] = "stages", ["Commit"] = "commits"
    };

    private static readonly string[] STRENGTH = ["takes", "uses", "reads", "stages", "commits"];

    // several folders may hold a class of the same name, each with its own constructor
    private readonly Lazy<ILookup<string, ClassDeclarationSyntax>> classes = new(() =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        )
            .Where(type => type.ParameterList is not null)
            .ToLookup(type => type.Identifier.Text)
    );

    /// <summary>
    /// What the given expressions of a ring do with the given parameters of the use case, by name and type: each
    /// as p, the parameter, how, what is done with it, and mem, whether it is the memory. Where several classes share
    /// a name, the one nearest the given namespace of the use case counts.
    /// </summary>
    public JsonArray Of(IEnumerable<ExpressionSyntax> made, IReadOnlyDictionary<string, string> parameters, string home = "")
    {
        var found = new List<(string P, string How)>();
        foreach (var expression in made) Walk(expression, parameters, found, home);
        return new JsonArray(
            found.GroupBy(touch => touch.P)
                .Select(touch => (JsonNode)new JsonObject
                {
                    ["p"] = touch.Key,
                    ["how"] = touch.MaxBy(each => Array.IndexOf(STRENGTH, each.How)).How,
                    ["mem"] = Memory(parameters[touch.Key])
                })
                .ToArray()
        );
    }

    private void Walk(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters, List<(string, string)> found, string home)
    {
        if (expression is ObjectCreationExpressionSyntax { ArgumentList: { } list } made)
        {
            for (var at = 0; at < list.Arguments.Count; at++)
            {
                var argument = list.Arguments[at].Expression;
                if (argument is ObjectCreationExpressionSyntax) Walk(argument, parameters, found, home);
                else
                    foreach (var name in Used(argument, parameters))
                        found.Add(
                            (
                                name,
                                How(
                                    Class(
                                        Named(made),
                                        list.Arguments.Count,
                                        home
                                    ),
                                    at,
                                    0
                                ) ?? Plain(parameters[name])
                            )
                        );
            }
            return;
        }
        foreach (var name in Used(expression, parameters)) found.Add(
            (name, Plain(parameters[name]))
        );
    }

    // the parameters of the use case an expression names
    private static IEnumerable<string> Used(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters) =>
        expression.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(identifier => identifier.Identifier.Text)
            .Where(parameters.ContainsKey)
            .Distinct();

    /// <summary>
    /// What the seed made by the given expression is built from: each parameter of its class as p, with its type as
    /// t, and, where the type is a record of the sources, its fields as f.
    /// </summary>
    public JsonArray Built(ExpressionSyntax seed, string home)
    {
        if (seed is not ObjectCreationExpressionSyntax { ArgumentList: { } list } made
            || Class(
                Named(made),
                list.Arguments.Count,
                home
            ) is not { } type
        )
            return [];
        return new JsonArray(
            type.ParameterList!.Parameters
                .Select(parameter =>
                    (JsonNode)new JsonObject
                    {
                        ["p"] = parameter.Identifier.Text,
                        ["t"] = Bare($"{parameter.Type}"),
                        ["f"] = new JsonArray(
                            Fields($"{parameter.Type}", home)
                                .Select(field => (JsonNode)field)
                                .ToArray()
                        )
                    }
                )
                .ToArray()
        );
    }

    // the fields of the record of the given type, as type and name, the one nested in the type's qualifier first
    private IEnumerable<string> Fields(string type, string home)
    {
        var parts = type.Split('<')[0]
            .Split('.');
        return trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<RecordDeclarationSyntax>()
        )
            .Where(record => record.Identifier.Text == parts[^1] && record.ParameterList is not null)
            .OrderByDescending(record => parts.Length > 1 && record.Parent is TypeDeclarationSyntax outer && outer.Identifier.Text == parts[^2])
            .ThenByDescending(record =>
                Shared(
                    Namespace(record),
                    home
                )
            )
            .FirstOrDefault()?
                   .ParameterList!.Parameters
                       .Select(field => $"{field.Type} {field.Identifier}")
               ?? [];
    }

    /// <summary>
    /// The conditions a use case is verified against, in their order: each by its name, the value it answers with
    /// where it holds, and its doc.
    /// </summary>
    public JsonArray Conditions(IEnumerable<ExpressionSyntax> conditions, string home) =>
        new(
            conditions.OfType<ObjectCreationExpressionSyntax>()
                .Select(made =>
                {
                    var name = made.Type switch
                    {
                        GenericNameSyntax generic => generic.Identifier.Text,
                        QualifiedNameSyntax qualified => qualified.Right.Identifier.Text,
                        var other => other.ToString()
                    };
                    var type = Class(name, made.ArgumentList?.Arguments.Count ?? 0, home);
                    var condition = new JsonObject { ["n"] = name };
                    // a case answers with the value its envelope is handed last
                    if (type?.BaseList?.Types
                        .OfType<PrimaryConstructorBaseTypeSyntax>()
                        .FirstOrDefault()?.ArgumentList.Arguments
                            .LastOrDefault()?.Expression
                        is ObjectCreationExpressionSyntax answer
                    )
                        condition["y"] = answer.Type.ToString()
                            .Split('<')[0]
                            .Split('.')[^1];
                    if (type is not null && Docs.Summary(type) is { } text) condition["txt"] = text;
                    return (JsonNode)condition;
                })
                .ToArray()
        );

    // the class of the given name made with the given number of arguments, the one nearest the given namespace first
    private ClassDeclarationSyntax? Class(string name, int arguments, string home) =>
        classes.Value[name]
            .Where(type => type.ParameterList!.Parameters.Count == arguments)
            .OrderByDescending(type =>
                Shared(
                    Namespace(type),
                    home
                )
            )
            .FirstOrDefault();

    // how many leading parts two namespaces share
    private static int Shared(string one, string other) =>
        one.Split('.')
            .Zip(
                other.Split('.')
            )
            .TakeWhile(pair => pair.First == pair.Second)
            .Count();

    /// <summary>The namespace the given node is declared in.</summary>
    public static string Namespace(SyntaxNode node) =>
        node.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .FirstOrDefault()?.Name
                .ToString() ?? "";

    // what the given class does with the parameter at the given position, where its source tells
    private string? How(ClassDeclarationSyntax? type, int at, int depth)
    {
        if (depth > 4 || type is null || at >= type.ParameterList!.Parameters.Count) return null;
        var parameter = type.ParameterList.Parameters[at].Identifier.Text;
        var deeds = new List<string>();
        foreach (var node in type.DescendantNodes())
        {
            if (node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax target } access }
                && target.Identifier.Text == parameter
            )
                deeds.Add(
                    DEEDS.GetValueOrDefault(access.Name.Identifier.Text, "reads")
                );
            if (node is ObjectCreationExpressionSyntax { ArgumentList: { } inner } made)
                for (var position = 0; position < inner.Arguments.Count; position++)
                    if (inner.Arguments[position].Expression is IdentifierNameSyntax handed && handed.Identifier.Text == parameter
                        && How(
                            Class(
                                Named(made),
                                inner.Arguments.Count,
                                Namespace(type)
                            ),
                            position,
                            depth + 1
                        ) is { } deed
                    )
                        deeds.Add(deed);
        }
        return deeds.Count == 0 ? null : deeds.MaxBy(deed => Array.IndexOf(STRENGTH, deed));
    }

    // what is done with a parameter whose use no source tells: the memory is used, a recall read, a value taken
    private static string Plain(string type) =>
        !Memory(type) ? "takes" : Bare(type) == "IRecall" ? "reads" : "uses";

    private static bool Memory(string type) =>
        MEMORY.Contains(
            Bare(type)
        );

    private static string Bare(string type) =>
        type.Split('<')[0]
            .Split('.')[^1];

    private static string Named(ObjectCreationExpressionSyntax made) => made.Type switch
    {
        GenericNameSyntax generic => generic.Identifier.Text,
        QualifiedNameSyntax qualified => qualified.Right is GenericNameSyntax right ? right.Identifier.Text : qualified.Right.Identifier.Text,
        var other => other.ToString()
    };
}
