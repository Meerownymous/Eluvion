using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The ring that a call of a chain adds, by the name of the call; a call that adds none is left out.</summary>
public sealed class StepRings(IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes)
    : MapEnvelope<string, Func<MemberCall, Ring>>(
        new AsMap<string, Func<MemberCall, Ring>>(
            ("Craft", call => StepRing(call, "craft", classes)),
            // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
            ("CraftOrElse", call => StepRing(call, "craft", classes)),
            ("CraftOrRetry", call => StepRing(call, "craft", classes)),
            ("CraftOrFallback", call => StepRing(call, "craft", classes)),
            ("Effect", call => EffectRing(call, classes)),
            // the attempts behind the effect are no reversal
            ("EffectOrRetry", call => StepRing(call, "effect", classes)),
            ("Trigger", call => StepRing(call, "trigger", classes)),
            ("Spread", call => NamedRing(call, "flow", docs)),
            ("Drained", call => NamedRing(call, "flow", docs) with { Doc = docs["DrainedSeed"] }),
            ("Matching", call => MatchingRing(call, docs, classes)),
            ("VerifiedAgainst", call => ConditionsRing(call, docs, classes)),
            ("AtLeast", call => GateRing(call, docs))
        )
    )
{
    // the ring of the step that the call is handed
    private static Ring StepRing(MemberCall call, string kind, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) =>
        new MadeRing(
            new HandedExpressions(call)
                .First(),
            kind,
            Code(call),
            classes
        ).Value();

    // the ring that goes by the name of the call itself, with the doc of the class of Eluvion that has this name too
    private static Ring NamedRing(MemberCall call, string kind, IMap<string, Doc> docs) =>
        new(
            call.Name,
            kind,
            Code(call)
        )
        {
            Doc = docs[call.Name]
        };

    // the ring of the effect that the call is handed, with the reversal behind it where there is one
    private static Ring EffectRing(MemberCall call, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes)
    {
        var effect = StepRing(call, "effect", classes);
        return new HandedExpressions(call)
            .Skip(1)
            .AsMapped(reversal =>
                new MadeRing(reversal, effect.Kind, effect.Code, classes)
                    .Value()
            ).AsMapped(reversal =>
                effect with
                {
                    Back = reversal.Name,
                    BackDoc = reversal.Doc
                }
            ).FirstOrDefault(effect);
    }

    // the ring of a flow narrowed to the values that a fact holds for, with that fact
    private static Ring MatchingRing(MemberCall call, IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes)
    {
        var matching = NamedRing(call, "flow", docs);
        return new HandedExpressions(call)
            .AsMapped(fact =>
                new MadeRing(fact, matching.Kind, matching.Code, classes)
                    .Value()
            ).AsMapped(fact =>
                matching with
                {
                    Fact = new Condition(fact.Name, Txt: fact.Doc.Txt)
                }
            ).FirstOrDefault(matching);
    }

    // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
    private static Ring ConditionsRing(MemberCall call, IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) =>
        NamedRing(call, "craft", docs) with
        {
            Step = "CraftSwitch",
            Conditions = new VerifiedConditions(
                classes,
                new HandedExpressions(call)
            ).ToList()
        };

    // the ring with the reactions that the call is handed behind its bound
    private static Ring GateRing(MemberCall call, IMap<string, Doc> docs) =>
        NamedRing(call, "effect", docs) with
        {
            Branches = new HandedExpressions(call)
                .Skip(1)
                .AsMapped(new MadeClassAnswer().Of)
                .ToList()
        };

    // the call as the source lays it out, from its "." on
    private static string Code(MemberCall call) =>
        new UnindentedCode(call.Call, call.Dot)
            .Str();
}
