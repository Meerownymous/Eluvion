using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>Rings that the calls of a chain add, by the name of the call, without calls that add none.</summary>
public sealed class StepRings(IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes)
    : MapEnvelope<string, Func<MemberCall, Ring>>(
        new AsMap<string, Func<MemberCall, Ring>>(
            ("Craft", call => StepRing(call, "craft", classes)),
            ("CraftOrElse", call => StepRing(call, "craft", classes)),
            ("CraftOrRetry", call => StepRing(call, "craft", classes)),
            ("CraftOrFallback", call => StepRing(call, "craft", classes)),
            ("Effect", call => EffectRingWithReversal(call, classes)),
            ("EffectOrRetry", call => StepRing(call, "effect", classes)),
            ("Trigger", call => StepRing(call, "trigger", classes)),
            ("Spread", call => RingNamedForCall(call, "flow", docs)),
            ("Drained", call => RingNamedForCall(call, "flow", docs)),
            ("Matching", call => CallRingWithStep(call, "flow", docs, classes)),
            ("VerifiedAgainst", call => ConditionsRing(call, docs, classes)),
            ("AtLeast", call => GateRingWithReactions(call, docs)),
            ("AllAttempted", call => CallRingWithStep(call, "effect", docs, classes))
        )
    )
{
    private static Ring StepRing(MemberCall call, string kind, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) =>
        new MadeRing(
            new HandedExpressions(call)
                .First(),
            kind,
            CodeFromDot(call),
            classes
        ).Value();

    private static Ring RingNamedForCall(MemberCall call, string kind, IMap<string, Doc> docs) =>
        new(
            call.Name,
            kind,
            CodeFromDot(call)
        )
        {
            Doc = docs[call.Name]
        };

    private static Ring EffectRingWithReversal(MemberCall call, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes)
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

    private static Ring CallRingWithStep(
        MemberCall call, string kind, IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes
    )
    {
        var ring = RingNamedForCall(call, kind, docs);
        return new HandedExpressions(call)
            .AsMapped(step =>
                new MadeRing(step, ring.Kind, ring.Code, classes)
                    .Value()
            ).AsMapped(step =>
                ring with
                {
                    Handed = new NamedDoc(step.Name, step.Doc.Txt)
                }
            ).FirstOrDefault(ring);
    }

    private static Ring ConditionsRing(MemberCall call, IMap<string, Doc> docs, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) =>
        RingNamedForCall(call, "craft", docs) with
        {
            Step = "CraftSwitch",
            Conditions = new VerifiedConditions(
                classes,
                new HandedExpressions(call)
            ).ToList()
        };

    private static Ring GateRingWithReactions(MemberCall call, IMap<string, Doc> docs) =>
        RingNamedForCall(call, "effect", docs) with
        {
            Branches = new HandedExpressions(call)
                .Skip(1)
                .AsMapped(new MadeClassAnswer().Of)
                .ToList()
        };

    private static string CodeFromDot(MemberCall call) =>
        new UnindentedCode(call.Call, call.Dot)
            .Str();
}
