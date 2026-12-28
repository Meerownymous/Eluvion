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
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes
) : ScalarEnvelope<Chain>(() =>
    new Chain(
        RingsFromSeedOutwards(useCase, chain, docs, classes),
        new ChainCalls(chain)
            .ToList(),
        ReversibleSectionBounds(
            new ChainCalls(chain),
            new StepRings(docs, classes)
        ),
        PossibleOutcomes(useCase),
        new DeclaredNamespace(useCase)
            .Str(),
        new DeclarationDoc(
            classes.Of(useCase)
        ).Value()
            .Txt
    )
)
{
    private static IReadOnlyList<string> PossibleOutcomes(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).SelectMany(envelope =>
                envelope.TypeArgumentList.Arguments
                    .TakeLast(1)
            ).Take(1)
            .SelectMany(yielded =>
                new UnionCasesAnswer()
                    .Of(yielded)
                    .DefaultIfEmpty(yielded)
            ).AsMapped(each =>
                new WrittenAnswer()
                    .Of(each)
            ).ToList();

    private static IEnumerable<TypeSyntax> WishOrNone(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ChildNodes()
                    .OfType<GenericNameSyntax>()
            ).AsFiltered(envelope => envelope.TypeArgumentList.Arguments.Count > 1)
            .AsMapped(envelope => envelope.TypeArgumentList.Arguments[0])
            .Take(1);

    private static Dictionary<string, TypeSyntax> WishAndConstructorParameters(ClassDeclarationSyntax declared) =>
        WishOrNone(declared)
            .AsMapped(wish => (Name: "wish", Written: wish))
            .Concat(
                new WrittenParameters([declared])
            ).DistinctBy(parameter => parameter.Name)
            .ToDictionary();

    private static ExpressionSyntax SeedOfChain(ExpressionSyntax chain) =>
        new ChainCalls(chain)
            .AsMapped(call => call.On)
            .FirstOrDefault(chain);

    private static ExpressionSyntax HeadSeed(ClassDeclarationSyntax useCase, ExpressionSyntax chain) =>
        // Yield makes the wish of a use case the seed that its chain begins with.
        WishOrNone(useCase)
            .AsMapped(_ => SyntaxFactory.ParseExpression("wish.AsSeed()"))
            .FirstOrDefault(
                SeedOfChain(chain)
            );

    private static string HeadCode(ClassDeclarationSyntax useCase, ExpressionSyntax chain) =>
        WishOrNone(useCase)
            .AsMapped(_ => $"{SeedOfChain(chain)}")
            .FirstOrDefault(
                "await "
                + new UnindentedCode(
                    SeedOfChain(chain)
                ).Str()
            );

    private static IReadOnlyList<Ring> RingsFromSeedOutwards(
        ClassDeclarationSyntax useCase,
        InvocationExpressionSyntax chain,
        IMap<string, Doc> docs,
        IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes
    )
    {
        var parameters = WishAndConstructorParameters(useCase);
        var seed = HeadSeed(useCase, chain);
        var calls = new ChainCalls(chain)
            .ToList();
        var rings = new StepRings(docs, classes);
        Ring WithTouches(Ring ring, IEnumerable<ExpressionSyntax> made) =>
            ring with
            {
                Touches = new RingTouches(classes, made, parameters)
                    .ToList()
            };
        return new RingCalls(calls, rings)
            .AsMapped(call =>
                WithTouches(
                    rings[call.Name](call) with
                    {
                        After = BracketAheadOfRing(
                            calls.SkipWhile(each => each != call)
                                .Skip(1),
                            rings
                        )
                    },
                    new HandedExpressions(call)
                )
            ).Prepend(
                WithTouches(
                    SeedRing(
                        seed,
                        HeadCode(useCase, chain),
                        docs,
                        classes
                    ) with
                    {
                        Parts = new SeedParts(classes, seed, parameters)
                            .ToList(),
                        After = BracketAheadOfRing(calls, rings)
                    },
                    [seed]
                )
            ).ToList();
    }

    private static Ring SeedRing(ExpressionSyntax seed, string code, IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) =>
        new SeededValues(seed)
            .AsMapped(value => new Ring($"{value}", "seed", code) { Doc = docs[".AsSeed()"] })
            .FirstOrDefault(
                new MadeRing(seed, "seed", code, classes)
                    .Value()
            );

    private static string BracketAheadOfRing(IEnumerable<MemberCall> calls, IMap<string, Func<MemberCall, Ring>> rings) =>
        calls.TakeWhile(call =>
            !new RingCalls([call], rings)
                .Any()
        ).AsFiltered(call => call.Name is "Reversible" or "Settled")
            .AsMapped(call =>
                new UnindentedCode(call.Call, call.Dot)
                    .Str()
            ).LastOrDefault("");

    private static IReadOnlyList<int> ReversibleSectionBounds(IEnumerable<MemberCall> calls, IMap<string, Func<MemberCall, Ring>> rings)
    {
        var section = new List<int>();
        // the rings so far, the seed being the first
        var ringCount = 1;
        foreach (var call in calls)
        {
            ringCount += new RingCalls([call], rings)
                .Count();
            if (call.Name == "Reversible") section.Add(ringCount);
            // a Settled without an open Reversible finishes a verified section, which is no reversible one
            if (call.Name == "Settled" && section.Count % 2 == 1) section.Add(ringCount - 1);
        }
        return section;
    }
}
