using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parameters in the head of a class that the given arguments fill, one for each argument the head has a place for.</summary>
public sealed class FilledParameters(IEnumerable<TypeDeclarationSyntax> parts, IEnumerable<ArgumentSyntax> arguments) : EnumerableEnvelope<ParameterSyntax>(
    arguments.SelectMany(argument => NamedOrPlacedParameter(parts, argument))
)
{
    private static IEnumerable<ParameterSyntax> NamedOrPlacedParameter(IEnumerable<TypeDeclarationSyntax> parts, ArgumentSyntax argument) =>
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
                        ParameterAtOrParams(
                            parts,
                            list.Arguments.IndexOf(argument)
                        )
                    )
            ).First();

    private static IEnumerable<ParameterSyntax> ParameterAtOrParams(IEnumerable<TypeDeclarationSyntax> parts, int at) =>
        new ClassParameters(parts)
            .Skip(at)
            .Concat(
                new ClassParameters(parts)
                    .AsFiltered(parameter => parameter.Modifiers.Any(SyntaxKind.ParamsKeyword))
            ).Take(1);
}
