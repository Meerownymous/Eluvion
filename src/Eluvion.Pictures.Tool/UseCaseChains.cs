using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// Every use case in the given sources, by the name of its class: a class whose primary constructor
/// hands a chain to SeedEnvelope. Each use case is its rings, from the seed outwards, each ring
/// described by the given docs, and by what it takes from outside the use case, as the given outside reads it.
/// </summary>
public sealed class UseCaseChains(IEnumerable<SyntaxTree> trees, Docs docs, Outside outside)
{
    /// <summary>Every use case in the given sources, what its rings take from outside read from the same sources.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees, Docs docs) : this(
        trees,
        docs,
        new Outside(trees)
    )
    { }

    /// <summary>Every use case, by the name of its class.</summary>
    public IReadOnlyDictionary<string, Chain> All() =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        )
            .SelectMany(type =>
                Envelopes(type)
                    .SelectMany(envelope =>
                        envelope.ArgumentList.Arguments
                            .Take(1)
                    )
                    .Select(argument => Unwrapped(argument.Expression))
                    .OfType<InvocationExpressionSyntax>()
                    .Take(1)
                    .Select(chain => (Name: type.Identifier.Text, Type: type, Chain: chain))
            )
            .GroupBy(useCase => useCase.Name)
            .ToDictionary(
                group => group.Key,
                group =>
                    Rings(
                        group.First()
                            .Chain,
                        Parameters(
                            group.First()
                                .Type
                        ),
                        Outside.Namespace(
                            group.First()
                                .Type
                        ),
                        Yields(
                            group.First()
                                .Type
                        )
                    )
            );

    // the SeedEnvelope the class wears and hands its chain
    private static IEnumerable<PrimaryConstructorBaseTypeSyntax> Envelopes(ClassDeclarationSyntax type) =>
        type.ChildNodes()
            .OfType<BaseListSyntax>()
            .SelectMany(list => list.Types)
            .OfType<PrimaryConstructorBaseTypeSyntax>()
            .Where(baseType =>
                baseType.ChildNodes()
                    .OfType<GenericNameSyntax>()
                    .Any(envelope => envelope.Identifier.Text == "SeedEnvelope")
            );

    // every value the use case can yield: the cases of the union it hands out, or its one type
    private static IReadOnlyList<string> Yields(ClassDeclarationSyntax type) =>
        Envelopes(type)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            )
            .SelectMany(envelope =>
                envelope.TypeArgumentList.Arguments
                    .Take(1)
            )
            .Take(1)
            .SelectMany(yielded =>
                new[] { yielded }
                    .OfType<GenericNameSyntax>()
                    .Where(union => union.Identifier.Text == "OneOf")
                    .SelectMany(union => union.TypeArgumentList.Arguments)
                    .DefaultIfEmpty(yielded)
            )
            .Select(each =>
                new WrittenType()
                    .Of(each)
            )
            .ToList();

    // the parameters of the use case's constructor, by name, each with its type
    private static Dictionary<string, string> Parameters(ClassDeclarationSyntax type) =>
        type.ChildNodes()
            .OfType<ParameterListSyntax>()
            .SelectMany(list => list.Parameters)
            .SelectMany(parameter =>
                parameter.ChildNodes()
                    .OfType<TypeSyntax>()
                    .Select(written => (parameter.Identifier.Text, written.ToString()))
            )
            .ToDictionary();

    // the chain the primary constructor hands to SeedEnvelope, its lambda, its await and its Yield left off
    private static ExpressionSyntax Unwrapped(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<LambdaExpressionSyntax>()
            .Select(lambda => lambda.ExpressionBody)
            .OfType<ExpressionSyntax>()
            .Concat(
                new[] { expression }
                    .OfType<AwaitExpressionSyntax>()
                    .Select(awaited => awaited.Expression)
            )
            .Select(Unwrapped)
            .Concat(
                Called(expression)
                    .Where(call => call.Name == "Yield")
                    .Select(call => call.On)
            )
            .DefaultIfEmpty(expression)
            .First();

    // the given expression where it is a call on a member of what stands before it: the name of the member, the call,
    // the "." it is called by, and what it is called on
    private static IEnumerable<(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On)> Called(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<InvocationExpressionSyntax>()
            .SelectMany(call =>
                call.ChildNodes()
                    .OfType<MemberAccessExpressionSyntax>()
                    .Select(access => (access.Name.Identifier.Text, call, access.OperatorToken, access.Expression))
            );

    // the calls of a chain from its seed outwards; the chain begins where no call is made on a member, or where a
    // value is made a seed
    private static IEnumerable<(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On)> Steps(ExpressionSyntax chain) =>
        Called(chain)
            .Where(call => call.Name != "AsSeed")
            .SelectMany(call =>
                Steps(call.On)
                    .Append(call)
            );

    // the seed of a chain: the expression its first call is made on, or a value made a seed
    private static ExpressionSyntax Seed(ExpressionSyntax chain) =>
        Called(chain)
            .Where(call => call.Name != "AsSeed")
            .Select(call => Seed(call.On))
            .DefaultIfEmpty(chain)
            .First();

    private Chain Rings(ExpressionSyntax chain, IReadOnlyDictionary<string, string> parameters, string home, IReadOnlyList<string> yields)
    {
        var head = Seed(chain);
        var asSeed = Called(head)
            .Any(call => call.Name == "AsSeed");
        var seedName = new[] { head }
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClass()
                    .Of(made.Type)
            )
            .Concat(
                Called(head)
                    .Select(call => call.On.ToString())
            )
            .Append(
                head.ToString()
            )
            .First();
        var rings = new List<Ring>
        {
            Touching(
                Ring(
                    seedName,
                    "seed",
                    "await " + Docs.Laid(head),
                    asSeed ? ".AsSeed()" : seedName
                ),
                [head],
                parameters,
                home
            )
        };
        var built = outside.Built(head, home);
        if (built.Count > 0) rings[0] = rings[0] with { Parts = built };
        var section = new List<int>();
        foreach (var (name, call, dot, _) in Steps(chain))
        {
            var args = call.ArgumentList.Arguments.Select(argument => argument.Expression)
                .ToList();
            // the call as the source lays it out, from its "." on
            var code = Docs.Laid(call, dot);
            var ring = name switch
            {
                // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
                "Craft" or "CraftOrElse" => [
                    Ring(
                        Named(args[0]),
                        "craft",
                        code
                    )
                ],
                "Effect" => [
                    Ring(
                        Named(args[0]),
                        "effect",
                        code
                    )
                ],
                "Trigger" => [
                    Ring(
                        Named(args[0]),
                        "trigger",
                        code
                    )
                ],
                "Spread" or "Drained" or "Matching" => [
                    Ring(name, "flow", code)
                ],
                // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
                "VerifiedAgainst" => [
                    Ring(name, "craft", code) with
                    {
                        Step = "CraftSwitch",
                        Conditions = outside.Conditions(args, home)
                    }
                ],
                "AtLeast" => [
                    Ring("AtLeast", "effect", code) with
                    {
                        Branches = args.Skip(1)
                            .Select(Named)
                            .ToList()
                    }
                ],
                _ => new List<Ring>()
            };
            if (name == "Effect" && args.Count > 1)
                ring = ring.Select(effect =>
                    effect with
                    {
                        Back = Named(args[1]),
                        BackDoc = docs.Of(
                            Named(args[1])
                        )
                            .FirstOrDefault()
                    }
                )
                    .ToList();
            if (name is "Reversible" or "Settled")
            {
                rings[^1] = rings[^1] with { After = code };
                section.Add(name == "Reversible" ? rings.Count : rings.Count - 1);
            }
            rings.AddRange(
                ring.Select(made => Touching(made, args, parameters, home))
            );
        }
        return new Chain(
            rings,
            // every class the chain makes, from the seed outwards, refusals and values included
            chain.DescendantNodesAndSelf()
                .OfType<ObjectCreationExpressionSyntax>()
                .Select(made =>
                    new MadeClass()
                        .Of(made.Type)
                )
                .Distinct()
                .ToList(),
            section,
            yields
        );
    }

    // the ring, with what the given expressions it is made of take from outside the use case
    private Ring Touching(Ring ring, IEnumerable<ExpressionSyntax> made, IReadOnlyDictionary<string, string> parameters, string home) =>
        outside.Of(made, parameters, home) is { Count: > 0 } touches ? ring with { Touches = touches } : ring;

    private Ring Ring(string name, string kind, string code) => Ring(name, kind, code, name);

    private Ring Ring(string name, string kind, string code, string described) =>
        new(
            name,
            kind,
            code,
            Doc: docs.Of(described)
                .FirstOrDefault()
        );

    // the class a step is made of, where it is made in place; the step as it stands otherwise
    private static string Named(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                new MadeClass()
                    .Of(made.Type)
            )
            .Append(
                expression.ToString()
            )
            .First();
}
