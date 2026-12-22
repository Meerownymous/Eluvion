using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The ring that a call of a chain adds, by the name of the call; a call that adds none is left out.</summary>
public sealed class StepRings(IMap<string, Doc> docs, IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations)
    : MapEnvelope<string, Func<MemberCall, Ring>>(
        new AsMap<string, Func<MemberCall, Ring>>(
            ("Craft", call => StepRing(call, "craft", docs)),
            // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
            ("CraftOrElse", call => StepRing(call, "craft", docs)),
            ("Effect", call => EffectRing(call, docs)),
            ("Trigger", call => StepRing(call, "trigger", docs)),
            ("Spread", call => NamedRing(call, "flow", docs)),
            ("Drained", call => NamedRing(call, "flow", docs)),
            ("Matching", call => NamedRing(call, "flow", docs)),
            ("VerifiedAgainst", call => VerifiedRing(call, docs, declarations)),
            ("AtLeast", call => GateRing(call, docs))
        )
    )
{
    // the ring of the step that the call is handed
    private static Ring StepRing(MemberCall call, string kind, IMap<string, Doc> docs) =>
        new MadeRing(
            new HandedExpressions(call)
                .First(),
            kind,
            Code(call),
            docs
        ).Value();

    // the ring that goes by the name of the call itself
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
    private static Ring EffectRing(MemberCall call, IMap<string, Doc> docs)
    {
        var effect = StepRing(call, "effect", docs);
        return new HandedExpressions(call)
            .Skip(1)
            .AsMapped(reversal =>
                new MadeRing(reversal, effect.Kind, effect.Code, docs)
                    .Value()
            ).AsMapped(reversal =>
                effect with
                {
                    Back = reversal.Name,
                    BackDoc = reversal.Doc
                }
            ).FirstOrDefault(effect);
    }

    // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
    private static Ring VerifiedRing(
        MemberCall call,
        IMap<string, Doc> docs,
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
    ) =>
        NamedRing(call, "craft", docs) with
        {
            Step = "CraftSwitch",
            Conditions = new VerifiedConditions(
                declarations,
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
