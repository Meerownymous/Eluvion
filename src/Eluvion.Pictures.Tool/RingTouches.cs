using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>What the expressions a ring is made of do with the parameters of its use case, as the given classes tell.</summary>
public sealed class RingTouches(
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
    IEnumerable<ExpressionSyntax> made,
    IReadOnlyDictionary<string, TypeSyntax> parameters
) : EnumerableEnvelope<Touch>(
    made.SelectMany(expression => DeedsOnParameters(classes, expression, parameters))
        .GroupBy(touch => touch.Parameter)
        .AsMapped(touch =>
            new Touch(
                touch.Key,
                touch.MaxBy(each => DeedStrength(each.How))
                    .How,
                Memory(parameters[touch.Key])
            )
        )
)
{
    // how many classes deep a parameter is followed that each one hands on to the next
    private const int DEEPEST_CLASS = 4;

    private static IEnumerable<(string Parameter, string How)> DeedsOnParameters(
        IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
        ExpressionSyntax expression,
        IReadOnlyDictionary<string, TypeSyntax> parameters
    ) =>
        new ObjectCreations([expression])
            .AsMapped(creation => Handed(classes, creation.Expression, creation.Arguments, parameters))
            .DefaultIfEmpty(
                UsedParameters(expression, parameters)
                    .AsMapped(name => (name, AssumedDeed(parameters[name])))
            ).First();

    private static IEnumerable<(string Parameter, string How)> Handed(
        IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
        ObjectCreationExpressionSyntax made,
        ArgumentListSyntax list,
        IReadOnlyDictionary<string, TypeSyntax> parameters
    ) =>
        list.Arguments.SelectMany(argument =>
            argument.ChildNodes()
                .OfType<ObjectCreationExpressionSyntax>()
                .AsMapped(inner => DeedsOnParameters(classes, inner, parameters))
                .DefaultIfEmpty(
                    UsedParameters(argument.Expression, parameters)
                        .AsMapped(name =>
                            (
                                name,
                                StrongestDeed(
                                    classes,
                                    classes.Of(made),
                                    argument,
                                    0
                                ).Append(
                                    AssumedDeed(parameters[name])
                                ).First()
                            )
                        )
                ).First()
        );

    private static IEnumerable<string> UsedParameters(ExpressionSyntax expression, IReadOnlyDictionary<string, TypeSyntax> parameters) =>
        expression.DescendantNodesAndSelf()
            .OfType<IdentifierNameSyntax>()
            .AsMapped(identifier => identifier.Identifier.Text)
            .AsFiltered(parameters.ContainsKey)
            .AsDistinct();

    private static IEnumerable<string> StrongestDeed(
        IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
        IReadOnlyList<TypeDeclarationSyntax> parts,
        ArgumentSyntax argument,
        int depth
    ) =>
        new FilledParameters(parts, [argument])
            .Take(depth <= DEEPEST_CLASS ? 1 : 0)
            .SelectMany(parameter => DeedsOnParameter(classes, parts, parameter.Identifier.Text, depth))
            .OrderByDescending(DeedStrength)
            .Take(1);

    private static IEnumerable<string> DeedsOnParameter(
        IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes,
        IReadOnlyList<TypeDeclarationSyntax> parts,
        string parameter,
        int depth
    ) =>
        new MemberCalls(
            parts.SelectMany(part => part.DescendantNodes())
        ).AsFiltered(call => call.On.ToString() == parameter)
            .AsMapped(call => DeedOfCall(call.Name))
            .Concat(
                new ObjectCreations(
                    parts.SelectMany(part => part.DescendantNodes())
                ).SelectMany(creation =>
                    creation.Arguments.Arguments.SelectMany(argument =>
                        argument.ChildNodes()
                            .OfType<IdentifierNameSyntax>()
                            .AsFiltered(handed => handed.Identifier.Text == parameter)
                            .SelectMany(_ =>
                                StrongestDeed(
                                    classes,
                                    classes.Of(creation.Expression),
                                    argument,
                                    depth + 1
                                )
                            )
                    )
                )
            );

    private static string AssumedDeed(TypeSyntax written) =>
        !Memory(written) ? "takes" : Bare(written) == "IRecall" ? "reads" : "uses";

    private static bool Memory(TypeSyntax written) =>
        Bare(written) is "IRecall" or "IBranch" or "IMemory" or "IMemorizing";

    private static string DeedOfCall(string method) =>
        method switch
        {
            "Save" or "Delete" => "stages",
            "Commit" => "commits",
            _ => "reads"
        };

    private static int DeedStrength(string how) =>
        how switch
        {
            "takes" => 0,
            "uses" => 1,
            "reads" => 2,
            "stages" => 3,
            "commits" => 4,
            _ => -1
        };

    private static string Bare(TypeSyntax written) =>
        new MadeClassAnswer()
            .Of(written);
}
