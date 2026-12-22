using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Each UseCaseEnvelope that the given class wears and hands a chain.</summary>
public sealed class UseCaseEnvelopes(ClassDeclarationSyntax declared) : EnumerableEnvelope<PrimaryConstructorBaseTypeSyntax>(
    declared.ChildNodes()
        .OfType<BaseListSyntax>()
        .SelectMany(list => list.Types)
        .OfType<PrimaryConstructorBaseTypeSyntax>()
        .Where(listed =>
            listed.ChildNodes()
                .OfType<GenericNameSyntax>()
                .Any(envelope => envelope.Identifier.Text == "UseCaseEnvelope")
        )
);
