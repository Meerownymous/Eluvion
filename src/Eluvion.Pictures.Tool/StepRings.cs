using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>The ring that a call of a chain adds, by the name of the call; a call that adds none is left out.</summary>
public sealed class StepRings(IMap<string, Doc> docs, IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations)
    : MapEnvelope<string, Func<MemberCall, Ring>>(
        new AsMap<string, Func<MemberCall, Ring>>(
            ("Craft", call => Stepped(call, "craft", docs)),
            // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
            ("CraftOrElse", call => Stepped(call, "craft", docs)),
            ("Effect", call => Reversible(call, docs)),
            ("Trigger", call => Stepped(call, "trigger", docs)),
            ("Spread", call => Named(call, "flow", docs)),
            ("Drained", call => Named(call, "flow", docs)),
            ("Matching", call => Named(call, "flow", docs)),
            ("VerifiedAgainst", call => Verified(call, docs, declarations)),
            ("AtLeast", call => Branched(call, docs))
        )
    )
{
    // the ring of the step that the call is handed
    private static Ring Stepped(MemberCall call, string kind, IMap<string, Doc> docs) =>
        new MadeRing(
            Handed(call)
                .First(),
            kind,
            Code(call),
            docs
        ).Value();

    // the ring that goes by the name of the call itself
    private static Ring Named(MemberCall call, string kind, IMap<string, Doc> docs) =>
        new(
            call.Name,
            kind,
            Code(call)
        )
        {
            Doc = docs[call.Name]
        };

    // the ring of the effect that the call is handed, with the reversal behind it where there is one
    private static Ring Reversible(MemberCall call, IMap<string, Doc> docs)
    {
        var effect = Stepped(call, "effect", docs);
        return Handed(call)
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
    private static Ring Verified(
        MemberCall call,
        IMap<string, Doc> docs,
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
    ) =>
        Named(call, "craft", docs) with
        {
            Step = "CraftSwitch",
            Conditions = new VerifiedConditions(
                declarations,
                Handed(call)
            ).ToList()
        };

    // the ring with the reactions that the call is handed behind its bound
    private static Ring Branched(MemberCall call, IMap<string, Doc> docs) =>
        Named(call, "effect", docs) with
        {
            Branches = Handed(call)
                .Skip(1)
                .AsMapped(new MadeClassAnswer().Of)
                .ToList()
        };

    private static IEnumerable<ExpressionSyntax> Handed(MemberCall call) =>
        call.Call.ArgumentList.Arguments.AsMapped(argument => argument.Expression);

    // the call as the source lays it out, from its "." on
    private static string Code(MemberCall call) =>
        new UnindentedCode(call.Call, call.Dot)
            .Str();
}
