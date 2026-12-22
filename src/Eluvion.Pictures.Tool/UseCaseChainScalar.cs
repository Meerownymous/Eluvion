using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The chain that the given use case is made of: its rings, what they take from outside and what it can yield.</summary>
public sealed class UseCaseChainScalar(
    ClassDeclarationSyntax useCase,
    InvocationExpressionSyntax chain,
    IMap<string, Doc> docs,
    ILookup<string, TypeDeclarationSyntax> declarations
) : ScalarEnvelope<Chain>(() => Read(useCase, chain, docs, declarations))
{
    // every value the use case can yield: the cases of the union it hands out, or its one type
    private static IReadOnlyList<string> Yields(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).SelectMany(envelope =>
                envelope.TypeArgumentList.Arguments
                    .TakeLast(1)
            ).Take(1)
            .SelectMany(yielded =>
                new[] { yielded }
                    .OfType<GenericNameSyntax>()
                    .Where(union => union.Identifier.Text == "OneOf")
                    .SelectMany(union => union.TypeArgumentList.Arguments)
                    .DefaultIfEmpty(yielded)
            ).Select(each =>
                new WrittenAnswer()
                    .Of(each)
            ).ToList();

    // the wish the use case hands its chain the seed of, as its type is written, where it is a use case of a wish
    private static IEnumerable<string> Wished(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).Where(envelope => envelope.TypeArgumentList.Arguments.Count > 1)
            .Select(envelope => $"{envelope.TypeArgumentList.Arguments[0]}")
            .Take(1);

    // what the use case is handed, by name, each with its type: its wish, and the parameters of its constructor
    private static Dictionary<string, string> Parameters(ClassDeclarationSyntax declared) =>
        Wished(declared)
            .Select(wish => (Name: "wish", Type: wish))
            .Concat(
                declared.ChildNodes()
                    .OfType<ParameterListSyntax>()
                    .SelectMany(list => list.Parameters)
                    .SelectMany(parameter =>
                        parameter.ChildNodes()
                            .OfType<TypeSyntax>()
                            .Select(written => (Name: parameter.Identifier.Text, Type: written.ToString()))
                    )
            ).DistinctBy(parameter => parameter.Name)
            .ToDictionary();

    // the calls of a chain from its seed outwards; the chain begins where no call is made on a member, or where a
    // value is made a seed
    private static IEnumerable<(string Name, InvocationExpressionSyntax Call, SyntaxToken Dot, ExpressionSyntax On)> Steps(ExpressionSyntax chain) =>
        new MemberCalls(chain)
            .Where(call => call.Name != "AsSeed")
            .SelectMany(call =>
                Steps(call.On)
                    .Append(call)
            );

    // the seed of a chain: the expression its first call is made on, or a value made a seed
    private static ExpressionSyntax Seed(ExpressionSyntax chain) =>
        new MemberCalls(chain)
            .Where(call => call.Name != "AsSeed")
            .Select(call => Seed(call.On))
            .DefaultIfEmpty(chain)
            .First();

    // the first ring of the use case, and its code; the seed a use case of a wish hands its chain is the wish made a
    // seed, as Yield makes it
    private static (ExpressionSyntax Seed, string Code) Head(ClassDeclarationSyntax useCase, ExpressionSyntax chain) =>
        Wished(useCase)
            .Select(_ => (SyntaxFactory.ParseExpression("wish.AsSeed()"), $"{Seed(chain)}"))
            .DefaultIfEmpty(
                (
                    Seed(chain),
                    "await "
                    + new LaidText(
                        Seed(chain)
                    ).Str()
                )
            ).First();

    private static Chain Read(
        ClassDeclarationSyntax useCase,
        InvocationExpressionSyntax chain,
        IMap<string, Doc> docs,
        ILookup<string, TypeDeclarationSyntax> declarations
    )
    {
        var parameters = Parameters(useCase);
        var home = new NamespaceText(useCase)
            .Str();
        var (head, headCode) = Head(useCase, chain);
        Ring Described(string name, string kind, string code) =>
            new(name, kind, code) { Doc = docs[name] };
        // the ring, with what the given expressions it is made of take from outside the use case
        Ring Touching(Ring ring, IEnumerable<ExpressionSyntax> made) =>
            ring with
            {
                Touches = new RingTouches(declarations, made, parameters, home)
                    .ToList()
            };
        var seeds = new MemberCalls(head)
            .ToList();
        var seedName = seeds.Select(call => call.On.ToString())
            .Append(
                new MadeClassAnswer()
                    .Of(head)
            ).First();
        var rings = new List<Ring>
        {
            Touching(
                new Ring(seedName, "seed", headCode)
                {
                    Doc = docs[seeds.Any(call => call.Name == "AsSeed") ? ".AsSeed()" : seedName],
                    Parts = new SeedParts(declarations, head, home, parameters)
                        .ToList()
                },
                [head]
            )
        };
        var section = new List<int>();
        foreach (var (name, call, dot, _) in Steps(chain))
        {
            var args = call.ArgumentList.Arguments.Select(argument => argument.Expression)
                .ToList();
            // the classes the step makes in place; an argument that makes none as it stands
            var made = args.Select(new MadeClassAnswer().Of)
                .ToList();
            // the call as the source lays it out, from its "." on
            var code = new LaidText(call, dot)
                .Str();
            var ring = name switch
            {
                // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
                "Craft" or "CraftOrElse" => [
                    Described(made[0], "craft", code)
                ],
                "Effect" => [
                    Described(made[0], "effect", code)
                ],
                "Trigger" => [
                    Described(made[0], "trigger", code)
                ],
                "Spread" or "Drained" or "Matching" => [
                    Described(name, "flow", code)
                ],
                // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
                "VerifiedAgainst" => [
                    Described(name, "craft", code) with
                    {
                        Step = "CraftSwitch",
                        Conditions = new VerifiedConditions(declarations, args, home)
                            .ToList()
                    }
                ],
                "AtLeast" => [
                    Described(name, "effect", code) with
                    {
                        Branches = made.Skip(1)
                            .ToList()
                    }
                ],
                _ => new List<Ring>()
            };
            if (name == "Effect" && args.Count > 1)
                ring = ring.Select(effect =>
                    effect with
                    {
                        Back = made[1],
                        BackDoc = docs[made[1]]
                    }
                ).ToList();
            if (name is "Reversible" or "Settled")
                rings[^1] = rings[^1] with { After = code };
            // a reversible section runs from the ring behind its Reversible to the ring ahead of its Settled
            if (name == "Reversible")
                section.Add(rings.Count);
            // a Settled without an open Reversible finishes a verified section, which is no reversible one
            if (name == "Settled" && section.Count % 2 == 1)
                section.Add(rings.Count - 1);
            rings.AddRange(
                ring.Select(each => Touching(each, args))
            );
        }
        return new Chain(
            rings,
            // every class the chain makes, from the seed outwards, refusals and values included
            chain.DescendantNodesAndSelf()
                .OfType<ObjectCreationExpressionSyntax>()
                .Select(new MadeClassAnswer().Of)
                .Distinct()
                .ToList(),
            section,
            Yields(useCase)
        );
    }
}
