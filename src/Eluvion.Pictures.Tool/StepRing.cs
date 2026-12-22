using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The ring that the given call of a chain adds, with its docs, its reversal, its conditions and its branches.</summary>
public sealed class StepRing(MemberCall call, IMap<string, Doc> docs, IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations)
    : ScalarEnvelope<Ring>(() =>
        Read(
            call.Name,
            // the call as the source lays it out, from its "." on
            new UnindentedCode(call.Call, call.Dot)
                .Str(),
            call.Call.ArgumentList.Arguments
                .AsMapped(argument => argument.Expression)
                .ToList(),
            docs,
            declarations
        )
    )
{
    private static Ring Read(
        string name,
        string code,
        IReadOnlyList<ExpressionSyntax> arguments,
        IMap<string, Doc> docs,
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
    ) =>
        name switch
        {
            // a craft with the answer it gives otherwise is a ring of the craft, as a plain one is
            "Craft" or "CraftOrElse" => Stepped("craft", code, arguments[0], docs),
            "Effect" => WithReversal(
                Stepped("effect", code, arguments[0], docs),
                arguments.Skip(1),
                docs
            ),
            "Trigger" => Stepped("trigger", code, arguments[0], docs),
            // the refusals and the steps after them run inside one CraftSwitch, so a run passes the ring as that
            "VerifiedAgainst" => new Ring(name, "craft", code)
            {
                Doc = docs[name],
                Step = "CraftSwitch",
                Conditions = new VerifiedConditions(declarations, arguments)
                    .ToList()
            },
            "AtLeast" => new Ring(name, "effect", code)
            {
                Doc = docs[name],
                Branches = arguments.Skip(1)
                    .AsMapped(new MadeClassAnswer().Of)
                    .ToList()
            },
            _ => new Ring(name, "flow", code) { Doc = docs[name] }
        };

    // the ring of the step that the call is handed: its class where it is made in place, or the argument as it stands
    private static Ring Stepped(string kind, string code, ExpressionSyntax step, IMap<string, Doc> docs) =>
        new(
            new MadeClassAnswer()
                .Of(step),
            kind,
            code
        )
        {
            Doc = docs[
                new WrittenClassAnswer()
                    .Of(step)
            ]
        };

    // the effect with the first of the given reversals, where there is one
    private static Ring WithReversal(Ring effect, IEnumerable<ExpressionSyntax> reversals, IMap<string, Doc> docs) =>
        reversals.AsMapped(reversal =>
            effect with
            {
                Back = new MadeClassAnswer()
                    .Of(reversal),
                BackDoc = docs[
                    new WrittenClassAnswer()
                        .Of(reversal)
                ]
            }
        ).FirstOrDefault(effect);
}
