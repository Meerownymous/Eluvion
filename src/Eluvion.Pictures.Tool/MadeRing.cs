using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The ring of a step under the name of its class, with the doc of that class where the code makes it in place.</summary>
public sealed class MadeRing(ExpressionSyntax step, string kind, string code, IMap<string, Doc> docs) : ScalarEnvelope<Ring>(() =>
    new Ring(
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
    }
);
