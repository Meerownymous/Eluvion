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
    private readonly Lazy<ILookup<string, (ClassDeclarationSyntax Type, ParameterListSyntax Parameters)>> classes = new(() =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        )
            .SelectMany(type =>
                type.ChildNodes()
                    .OfType<ParameterListSyntax>()
                    .Select(parameters => (Type: type, Parameters: parameters))
            )
            .ToLookup(type => type.Type.Identifier.Text)
    );

    /// <summary>
    /// What the given expressions of a ring do with the given parameters of the use case, by name and type: each
    /// parameter, what is done with it, and whether it is the memory. Where several classes share a name, the one
    /// nearest the given namespace of the use case counts.
    /// </summary>
    public IReadOnlyList<Touch> Of(IEnumerable<ExpressionSyntax> made, IReadOnlyDictionary<string, string> parameters, string home = "") =>
        made.SelectMany(expression => Touched(expression, parameters, home))
            .GroupBy(touch => touch.Parameter)
            .Select(touch =>
                new Touch(
                    touch.Key,
                    touch.MaxBy(each => Array.IndexOf(STRENGTH, each.How))
                        .How,
                    Memory(parameters[touch.Key])
                )
            )
            .ToList();

    // what an expression does with the parameters it names: a class made in place by what the class does with what
    // it is handed, anything else by the kind of each parameter
    private IEnumerable<(string Parameter, string How)> Touched(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters, string home) =>
        Creations(expression)
            .Select(creation => Handed(creation.Made, creation.Arguments, parameters, home))
            .DefaultIfEmpty(
                Used(expression, parameters)
                    .Select(name => (name, Plain(parameters[name])))
            )
            .First();

    private IEnumerable<(string Parameter, string How)> Handed(
        ObjectCreationExpressionSyntax made,
        ArgumentListSyntax list,
        IReadOnlyDictionary<string, string> parameters,
        string home
    ) =>
        list.Arguments.SelectMany((argument, at) =>
            argument.ChildNodes()
                .OfType<ObjectCreationExpressionSyntax>()
                .Select(inner => Touched(inner, parameters, home))
                .DefaultIfEmpty(
                    Used(argument.Expression, parameters)
                        .Select(name =>
                            (
                                name,
                                How(
                                    Class(
                                        new MadeClass()
                                            .Of(made.Type),
                                        list.Arguments.Count,
                                        home
                                    ),
                                    at,
                                    0
                                )
                                    .Append(
                                        Plain(parameters[name])
                                    )
                                    .First()
                            )
                        )
                )
                .First()
        );

    // the given expression where it makes a class in place and hands it arguments, with those arguments
    private static IEnumerable<(ObjectCreationExpressionSyntax Made, ArgumentListSyntax Arguments)> Creations(SyntaxNode expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .SelectMany(made =>
                made.ChildNodes()
                    .OfType<ArgumentListSyntax>()
                    .Select(arguments => (made, arguments))
            );

    // the parameters of the use case an expression names
    private static IEnumerable<string> Used(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters) =>
        expression.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(identifier => identifier.Identifier.Text)
            .Where(parameters.ContainsKey)
            .Distinct();

    /// <summary>
    /// What the seed made by the given expression is built from: each parameter of its class with its type, and,
    /// where the type is a record of the sources, its fields.
    /// </summary>
    public IReadOnlyList<Part> Built(ExpressionSyntax seed, string home) =>
        Creations(seed)
            .SelectMany(creation =>
                Class(
                    new MadeClass()
                        .Of(creation.Made.Type),
                    creation.Arguments.Arguments.Count,
                    home
                )
            )
            .SelectMany(type => type.Parameters.Parameters)
            .Select(parameter =>
                new Part(
                    parameter.Identifier.Text,
                    Bare($"{parameter.Type}"),
                    Fields($"{parameter.Type}", home)
                        .ToList()
                )
            )
            .ToList();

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
            .Where(record => record.Identifier.Text == parts[^1])
            .SelectMany(record =>
                record.ChildNodes()
                    .OfType<ParameterListSyntax>()
                    .Select(fields => (Record: record, Fields: fields))
            )
            .OrderByDescending(record =>
                parts.Length > 1
                && record.Record.Ancestors()
                    .Take(1)
                    .OfType<TypeDeclarationSyntax>()
                    .Any(outer => outer.Identifier.Text == parts[^2])
            )
            .ThenByDescending(record =>
                Shared(
                    Namespace(record.Record),
                    home
                )
            )
            .Take(1)
            .SelectMany(record => record.Fields.Parameters)
            .Select(field => $"{field.Type} {field.Identifier}");
    }

    /// <summary>
    /// The conditions a use case is verified against, in their order: each by its name, the value it answers with
    /// where it holds, and its doc.
    /// </summary>
    public IReadOnlyList<Condition> Conditions(IEnumerable<ExpressionSyntax> conditions, string home) =>
        conditions.OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                (
                    Name: new MadeClass()
                        .Of(made.Type),
                    Type: Class(
                        new MadeClass()
                            .Of(made.Type),
                        made.ChildNodes()
                            .OfType<ArgumentListSyntax>()
                            .Sum(arguments => arguments.Arguments.Count),
                        home
                    )
                        .Select(type => type.Type)
                        .ToList()
                )
            )
            .Select(made =>
                new Condition(
                    made.Name,
                    // a case answers with the value its envelope is handed last
                    made.Type
                        .SelectMany(type =>
                            type.ChildNodes()
                                .OfType<BaseListSyntax>()
                        )
                        .SelectMany(list => list.Types)
                        .OfType<PrimaryConstructorBaseTypeSyntax>()
                        .Take(1)
                        .SelectMany(envelope => envelope.ArgumentList.Arguments.TakeLast(1))
                        .SelectMany(argument =>
                            argument.ChildNodes()
                                .OfType<ObjectCreationExpressionSyntax>()
                        )
                        .Select(answer =>
                            answer.Type.ToString()
                                .Split('<')[0]
                                .Split('.')[^1]
                        )
                        .FirstOrDefault(),
                    made.Type
                        .SelectMany(Docs.Summary)
                        .FirstOrDefault()
                )
            )
            .ToList();

    // the class of the given name made with the given number of arguments, the one nearest the given namespace
    // first; none where the sources hold no such class
    private IEnumerable<(ClassDeclarationSyntax Type, ParameterListSyntax Parameters)> Class(string name, int arguments, string home) =>
        classes.Value[name]
            .Where(type => type.Parameters.Parameters.Count == arguments)
            .OrderByDescending(type =>
                Shared(
                    Namespace(type.Type),
                    home
                )
            )
            .Take(1);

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
            .Select(space => space.Name.ToString())
            .FirstOrDefault("");

    // what the given class does with the parameter at the given position, where its source tells
    private IEnumerable<string> How(IEnumerable<(ClassDeclarationSyntax Type, ParameterListSyntax Parameters)> type, int at, int depth) =>
        type.Where(_ => depth <= 4)
            .Where(each => at < each.Parameters.Parameters.Count)
            .SelectMany(each => Deeds(each.Type, each.Parameters.Parameters[at].Identifier.Text, depth))
            .OrderByDescending(deed => Array.IndexOf(STRENGTH, deed))
            .Take(1);

    // what the class does with its parameter of the given name: a call on it, and what a class it hands it to does
    private IEnumerable<string> Deeds(ClassDeclarationSyntax type, string parameter, int depth) =>
        type.DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
            )
            .Where(access =>
                access.ChildNodes()
                    .Take(1)
                    .OfType<IdentifierNameSyntax>()
                    .Any(target => target.Identifier.Text == parameter)
            )
            .Select(access => DEEDS.GetValueOrDefault(access.Name.Identifier.Text, "reads"))
            .Concat(
                type.DescendantNodes()
                    .SelectMany(Creations)
                    .SelectMany(creation =>
                        creation.Arguments.Arguments.SelectMany((argument, position) =>
                            argument.ChildNodes()
                                .OfType<IdentifierNameSyntax>()
                                .Where(handed => handed.Identifier.Text == parameter)
                                .SelectMany(_ =>
                                    How(
                                        Class(
                                            new MadeClass()
                                                .Of(creation.Made.Type),
                                            creation.Arguments.Arguments.Count,
                                            Namespace(type)
                                        ),
                                        position,
                                        depth + 1
                                    )
                                )
                        )
                    )
            );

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
}
