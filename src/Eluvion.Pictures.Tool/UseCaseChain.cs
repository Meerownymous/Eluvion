using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The chain that the given use case is made of: its rings, what they take from outside and what it can yield.</summary>
public sealed class UseCaseChain(
    ClassDeclarationSyntax useCase,
    InvocationExpressionSyntax chain,
    IMap<string, Doc> docs,
    IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
) : ScalarEnvelope<Chain>(() =>
    new Chain(
        Rings(useCase, chain, docs, declarations),
        Made(chain),
        Section(
            new ChainCalls(chain)
                .ToList()
        ),
        Yields(useCase),
        new DeclaredNamespace(useCase)
            .Str()
    )
)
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
                    .AsFiltered(union => union.Identifier.Text == "OneOf")
                    .SelectMany(union => union.TypeArgumentList.Arguments)
                    .DefaultIfEmpty(yielded)
            ).AsMapped(each =>
                new WrittenAnswer()
                    .Of(each)
            ).ToList();

    // the wish the use case hands its chain the seed of, as its type is written, where it is a use case of a wish
    private static IEnumerable<string> Wished(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).AsFiltered(envelope => envelope.TypeArgumentList.Arguments.Count > 1)
            .AsMapped(envelope => $"{envelope.TypeArgumentList.Arguments[0]}")
            .Take(1);

    // what the use case is handed, by name, each with its type: its wish, and the parameters of its constructor
    private static Dictionary<string, string> Parameters(ClassDeclarationSyntax declared) =>
        Wished(declared)
            .AsMapped(wish => (Name: "wish", Type: wish))
            .Concat(
                new ClassParameters(declared)
                    .SelectMany(parameter =>
                        parameter.ChildNodes()
                            .OfType<TypeSyntax>()
                            .AsMapped(written => (Name: parameter.Identifier.Text, Type: written.ToString()))
                    )
            ).DistinctBy(parameter => parameter.Name)
            .ToDictionary();

    // the seed of a chain: the expression its first call is made on, or a value made a seed
    private static ExpressionSyntax Seed(ExpressionSyntax chain) =>
        new ChainCalls(chain)
            .AsMapped(call => call.On)
            .FirstOrDefault(chain);

    // the first ring of the use case, and its code; the seed a use case of a wish hands its chain is the wish made a
    // seed, as Yield makes it
    private static (ExpressionSyntax Seed, string Code) Head(ClassDeclarationSyntax useCase, ExpressionSyntax chain) =>
        Wished(useCase)
            .AsMapped(_ => (SyntaxFactory.ParseExpression("wish.AsSeed()"), $"{Seed(chain)}"))
            .DefaultIfEmpty(
                (
                    Seed(chain),
                    "await "
                    + new UnindentedCode(
                        Seed(chain)
                    ).Str()
                )
            ).First();

    // the rings from the seed outwards, each with what it takes from outside the use case and the bracket behind it
    private static IReadOnlyList<Ring> Rings(
        ClassDeclarationSyntax useCase,
        InvocationExpressionSyntax chain,
        IMap<string, Doc> docs,
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
    )
    {
        var parameters = Parameters(useCase);
        var (seed, code) = Head(useCase, chain);
        var calls = new ChainCalls(chain)
            .ToList();
        // the ring, with what the given expressions it is made of do with the parameters
        Ring Touching(Ring ring, IEnumerable<ExpressionSyntax> made) =>
            ring with
            {
                Touches = new RingTouches(declarations, made, parameters)
                    .ToList()
            };
        return calls.Index()
            .AsFiltered(call => IsRing(call.Item))
            .AsMapped(call =>
                Touching(
                    new StepRing(call.Item, docs, declarations)
                        .Value() with
                    {
                        After = Bracket(
                            calls.Skip(call.Index + 1)
                        )
                    },
                    call.Item.Call.ArgumentList.Arguments.AsMapped(argument => argument.Expression)
                )
            ).Prepend(
                Touching(
                    SeedRing(seed, code, docs) with
                    {
                        Parts = new SeedParts(declarations, seed, parameters)
                            .ToList(),
                        After = Bracket(calls)
                    },
                    [seed]
                )
            ).ToList();
    }

    // the ring of the given seed: the value that a call makes a seed, or the class the seed is made of
    private static Ring SeedRing(ExpressionSyntax seed, string code, IMap<string, Doc> docs) =>
        new MemberCalls([seed])
            .AsMapped(call => new Ring($"{call.On}", "seed", code) { Doc = docs[".AsSeed()"] })
            .FirstOrDefault(
                new Ring(
                    new MadeClassAnswer()
                        .Of(seed),
                    "seed",
                    code
                )
                {
                    Doc = docs[
                        new WrittenClassAnswer()
                            .Of(seed)
                    ]
                }
            );

    // whether the call adds a ring; Reversible and Settled are brackets around rings, and any other call adds none
    private static bool IsRing(MemberCall call) =>
        call.Name is "Craft" or "CraftOrElse" or "Effect" or "Trigger" or "Spread" or "Drained" or "Matching" or "VerifiedAgainst" or "AtLeast";

    // the code of the last bracket among the given calls ahead of the next ring; an empty text where none stands there
    private static string Bracket(IEnumerable<MemberCall> calls) =>
        calls.TakeWhile(call => !IsRing(call))
            .AsFiltered(call => call.Name is "Reversible" or "Settled")
            .AsMapped(call =>
                new UnindentedCode(call.Call, call.Dot)
                    .Str()
            ).LastOrDefault("");

    // each reversible section as its first and its last ring: the one behind its Reversible, the one ahead of its Settled
    private static IReadOnlyList<int> Section(IReadOnlyList<MemberCall> calls)
    {
        var section = new List<int>();
        // the rings so far, the seed being the first
        var rings = 1;
        foreach (var call in calls)
        {
            if (IsRing(call)) rings++;
            if (call.Name == "Reversible") section.Add(rings);
            // a Settled without an open Reversible finishes a verified section, which is no reversible one
            if (call.Name == "Settled" && section.Count % 2 == 1) section.Add(rings - 1);
        }
        return section;
    }

    // every class the chain makes, from the seed outwards, refusals and values included
    private static IReadOnlyList<string> Made(ExpressionSyntax chain) =>
        chain.DescendantNodesAndSelf()
            .OfType<ObjectCreationExpressionSyntax>()
            .AsMapped(new MadeClassAnswer().Of)
            .AsDistinct()
            .ToList();
}
