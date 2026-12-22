using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parameter that an argument fills in the head of the class of the given parts; none where the head has no place for it.</summary>
public sealed class FilledParameter(IEnumerable<TypeDeclarationSyntax> parts, ArgumentSyntax argument) : EnumerableEnvelope<ParameterSyntax>(() =>
    argument.ChildNodes()
        .OfType<NameColonSyntax>()
        .AsMapped(named =>
            new ClassParameters(parts)
                .AsFiltered(parameter => parameter.Identifier.ValueText == named.Name.Identifier.ValueText)
        ).DefaultIfEmpty(
            argument.Ancestors()
                .OfType<ArgumentListSyntax>()
                .Take(1)
                .SelectMany(list =>
                    Placed(
                        parts,
                        list.Arguments.IndexOf(argument)
                    )
                )
        ).First()
)
{
    // the parameter at the given place, or the params one that takes every argument from its own place on
    private static IEnumerable<ParameterSyntax> Placed(IEnumerable<TypeDeclarationSyntax> parts, int at) =>
        new ClassParameters(parts)
            .Skip(at)
            .Concat(
                new ClassParameters(parts)
                    .AsFiltered(parameter => parameter.Modifiers.Any(SyntaxKind.ParamsKeyword))
            ).Take(1);
}
