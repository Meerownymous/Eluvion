using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>What the expressions a ring is made of do with the parameters of its use case, read from the given declarations.</summary>
public sealed class RingTouches(
    IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
    IEnumerable<ExpressionSyntax> made,
    IReadOnlyDictionary<string, string> parameters
) : EnumerableEnvelope<Touch>(
    made.SelectMany(expression => Touched(declarations, expression, parameters))
        .GroupBy(touch => touch.Parameter)
        .AsMapped(touch =>
            new Touch(
                touch.Key,
                touch.MaxBy(each => Strength(each.How))
                    .How,
                Memory(parameters[touch.Key])
            )
        )
)
{
    // how many classes deep a parameter is followed that each one hands on to the next
    private const int DEEPEST_CLASS = 4;

    // what an expression does with the parameters it names: a class made in place by what the class does with what
    // it is handed, anything else by the kind of each parameter
    private static IEnumerable<(string Parameter, string How)> Touched(
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
        ExpressionSyntax expression,
        IReadOnlyDictionary<string, string> parameters
    ) =>
        Creations(expression)
            .AsMapped(creation => Handed(declarations, creation.Made, creation.Arguments, parameters))
            .DefaultIfEmpty(
                Used(expression, parameters)
                    .AsMapped(name => (name, Plain(parameters[name])))
            ).First();

    private static IEnumerable<(string Parameter, string How)> Handed(
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
        ObjectCreationExpressionSyntax made,
        ArgumentListSyntax list,
        IReadOnlyDictionary<string, string> parameters
    ) =>
        list.Arguments.SelectMany((argument, at) =>
            argument.ChildNodes()
                .OfType<ObjectCreationExpressionSyntax>()
                .AsMapped(inner => Touched(declarations, inner, parameters))
                .DefaultIfEmpty(
                    Used(argument.Expression, parameters)
                        .AsMapped(name =>
                            (
                                name,
                                How(
                                    declarations,
                                    new NearestClassAnswer(declarations)
                                        .Of(made),
                                    at,
                                    0
                                ).Append(
                                    Plain(parameters[name])
                                ).First()
                            )
                        )
                ).First()
        );

    // the given expression where it makes a class in place and hands it arguments, with those arguments
    private static IEnumerable<(ObjectCreationExpressionSyntax Made, ArgumentListSyntax Arguments)> Creations(SyntaxNode expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .SelectMany(made =>
                made.ChildNodes()
                    .OfType<ArgumentListSyntax>()
                    .AsMapped(arguments => (made, arguments))
            );

    // the parameters of the use case an expression names
    private static IEnumerable<string> Used(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters) =>
        expression.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .AsMapped(identifier => identifier.Identifier.Text)
            .AsFiltered(parameters.ContainsKey)
            .AsDistinct();

    // what the class does with the parameter at the given position, where its source tells
    private static IEnumerable<string> How(
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
        TypeDeclarationSyntax declared,
        int at,
        int depth
    ) =>
        new ClassParameters(declared)
            .Skip(at)
            .Take(depth <= DEEPEST_CLASS ? 1 : 0)
            .SelectMany(parameter => Deeds(declarations, declared, parameter.Identifier.Text, depth))
            .OrderByDescending(Strength)
            .Take(1);

    // what the class does with its parameter of the given name: a call on it, and what a class it hands it to does
    private static IEnumerable<string> Deeds(
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
        TypeDeclarationSyntax declared,
        string parameter,
        int depth
    ) =>
        new MemberCalls(
            declared.DescendantNodes()
        ).AsFiltered(call => call.On.ToString() == parameter)
            .AsMapped(call => Deed(call.Name))
            .Concat(
                declared.DescendantNodes()
                    .SelectMany(Creations)
                    .SelectMany(creation =>
                        creation.Arguments.Arguments.SelectMany((argument, position) =>
                            argument.ChildNodes()
                                .OfType<IdentifierNameSyntax>()
                                .AsFiltered(handed => handed.Identifier.Text == parameter)
                                .SelectMany(_ =>
                                    How(
                                        declarations,
                                        Meant(declarations, declared, creation.Made),
                                        position,
                                        depth + 1
                                    )
                                )
                        )
                    )
            );

    // the class that a creation inside of the given class means
    private static TypeDeclarationSyntax Meant(
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations,
        TypeDeclarationSyntax declared,
        ObjectCreationExpressionSyntax made
    ) =>
        new NearestClassAnswer(
            new NearestDeclarations(
                declarations,
                new DeclaredNamespace(declared)
                    .Str()
            )
        ).Of(made);

    // what is done with a parameter whose use no source tells: the memory is used, a recall read, a value taken
    private static string Plain(string className) =>
        !Memory(className) ? "takes" : Bare(className) == "IRecall" ? "reads" : "uses";

    private static bool Memory(string className) =>
        Bare(className) is "IRecall" or "IBranch" or "IMemory" or "IMemorizing";

    // what a call on the memory does, by the name of the method; any other call reads
    private static string Deed(string method) =>
        method switch
        {
            "Save" or "Delete" => "stages",
            "Commit" => "commits",
            _ => "reads"
        };

    // how much a ring does with a parameter, the least first
    private static int Strength(string how) =>
        how switch
        {
            "takes" => 0,
            "uses" => 1,
            "reads" => 2,
            "stages" => 3,
            "commits" => 4,
            _ => -1
        };

    private static string Bare(string className) =>
        new BareClassName(className)
            .Str();
}
