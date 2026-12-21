using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>What the expressions a ring is made of do with the parameters of its use case, read from the given declarations.</summary>
public sealed class RingTouches(
    ILookup<string, TypeDeclarationSyntax> declarations,
    IEnumerable<ExpressionSyntax> made,
    IReadOnlyDictionary<string, string> parameters,
    string home = ""
) : IReadOnlyList<Touch>
{
    public Touch this[int index] =>
        Read()
            .ElementAt(index);

    public int Count =>
        Read()
            .Count();

    public IEnumerator<Touch> GetEnumerator() =>
        Read()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<Touch> Read() =>
        made.SelectMany(expression => Touched(expression, parameters, home))
            .GroupBy(touch => touch.Parameter)
            .Select(touch =>
                new Touch(
                    touch.Key,
                    touch.MaxBy(each => Strength(each.How))
                        .How,
                    Memory(parameters[touch.Key])
                )
            );

    // what an expression does with the parameters it names: a class made in place by what the class does with what
    // it is handed, anything else by the kind of each parameter
    private IEnumerable<(string Parameter, string How)> Touched(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters, string home) =>
        Creations(expression)
            .Select(creation => Handed(creation.Made, creation.Arguments, parameters, home))
            .DefaultIfEmpty(
                Used(expression, parameters)
                    .Select(name => (name, Plain(parameters[name])))
            ).First();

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
                                        new MadeClassAnswer()
                                            .Of(made.Type),
                                        list.Arguments.Count,
                                        home
                                    ),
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
                    .Select(arguments => (made, arguments))
            );

    // the parameters of the use case an expression names
    private static IEnumerable<string> Used(ExpressionSyntax expression, IReadOnlyDictionary<string, string> parameters) =>
        expression.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .Select(identifier => identifier.Identifier.Text)
            .Where(parameters.ContainsKey)
            .Distinct();

    // the class of the given name made with the given number of arguments, the one nearest the given namespace;
    // none where the sources hold no such class
    private IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> Class(string name, int arguments, string home) =>
        declarations.Nearest(name, arguments, home)
            .Take(1);

    // what the given class does with the parameter at the given position, where its source tells
    private IEnumerable<string> How(IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> classes, int at, int depth) =>
        classes.Where(_ => depth <= 4)
            .Where(each => at < each.Parameters.Parameters.Count)
            .SelectMany(each => Deeds(each.Class, each.Parameters.Parameters[at].Identifier.Text, depth))
            .OrderByDescending(Strength)
            .Take(1);

    // what the class does with its parameter of the given name: a call on it, and what a class it hands it to does
    private IEnumerable<string> Deeds(ClassDeclarationSyntax declared, string parameter, int depth) =>
        declared.DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
            ).Where(access =>
                access.ChildNodes()
                    .Take(1)
                    .OfType<IdentifierNameSyntax>()
                    .Any(target => target.Identifier.Text == parameter)
            ).Select(access => Deed(access.Name.Identifier.Text))
            .Concat(
                declared.DescendantNodes()
                    .SelectMany(Creations)
                    .SelectMany(creation =>
                        creation.Arguments.Arguments.SelectMany((argument, position) =>
                            argument.ChildNodes()
                                .OfType<IdentifierNameSyntax>()
                                .Where(handed => handed.Identifier.Text == parameter)
                                .SelectMany(_ =>
                                    How(
                                        Class(
                                            new MadeClassAnswer()
                                                .Of(creation.Made.Type),
                                            creation.Arguments.Arguments.Count,
                                            new NamespaceText(declared)
                                                .Text()
                                        ),
                                        position,
                                        depth + 1
                                    )
                                )
                        )
                    )
            );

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
        className.Split('<')[0]
            .Split('.')[^1];
}
