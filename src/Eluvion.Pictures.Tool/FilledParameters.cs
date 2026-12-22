using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parameters in the head of a class that the given arguments fill, one for each argument the head has a place for.</summary>
public sealed class FilledParameters(IEnumerable<TypeDeclarationSyntax> parts, IEnumerable<ArgumentSyntax> arguments) : EnumerableEnvelope<ParameterSyntax>(
    arguments.SelectMany(argument => Filled(parts, argument))
)
{
    // the parameter that the argument names, or the one at its place; none where the head has no place for it
    private static IEnumerable<ParameterSyntax> Filled(IEnumerable<TypeDeclarationSyntax> parts, ArgumentSyntax argument) =>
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
            ).First();

    // the parameter at the given place, or the params one that takes every argument from its own place on
    private static IEnumerable<ParameterSyntax> Placed(IEnumerable<TypeDeclarationSyntax> parts, int at) =>
        new ClassParameters(parts)
            .Skip(at)
            .Concat(
                new ClassParameters(parts)
                    .AsFiltered(parameter => parameter.Modifiers.Any(SyntaxKind.ParamsKeyword))
            ).Take(1);
}
