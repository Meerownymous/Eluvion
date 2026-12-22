using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Each UseCaseEnvelope among the bases of the given class, with the chain the class hands it.</summary>
public sealed class UseCaseBases(ClassDeclarationSyntax declared) : EnumerableEnvelope<PrimaryConstructorBaseTypeSyntax>(
    new ClassBases([declared])
        .OfType<PrimaryConstructorBaseTypeSyntax>()
        .Where(listed =>
            listed.ChildNodes()
                .OfType<GenericNameSyntax>()
                .Any(envelope => envelope.Identifier.Text == "UseCaseEnvelope")
        )
);
