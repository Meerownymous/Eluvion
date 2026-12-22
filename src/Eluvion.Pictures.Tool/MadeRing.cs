using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tool;

/// <summary>The ring of a step under the name of its class, with the doc of that class where the code makes it in place.</summary>
public sealed class MadeRing(ExpressionSyntax step, string kind, string code, Compilation sources) : ScalarEnvelope<Ring>(() =>
    new Ring(
        new MadeClassAnswer()
            .Of(step),
        kind,
        code
    )
    {
        Doc = new DeclarationDoc(
            new[] { step }
                .OfType<ObjectCreationExpressionSyntax>()
                .AsMapped(made => made.Type)
                .SelectMany(new ClassPartsAnswer(sources).Of)
                .ToList()
        ).Value()
    }
);
