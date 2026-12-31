using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Options;

/// <summary>Everything in one option that no rule can use, with one sentence for each mistake.</summary>
public sealed class OptionMistakes(string key, AnalyzerConfigOptions options, Compilation compilation) : IEnumerable<string>
{
    private readonly SymbolDisplayFormat fullName = new(typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces);

    public IEnumerator<string> GetEnumerator() =>
        (
            key switch
            {
                "eluvion.use_case_interfaces" or "eluvion.union_types" or "eluvion.storing_types" => Mistakes(OfName),
                "eluvion.stored_types" => Mistakes(OfFullName),
                "eluvion.stored_namespaces" => Mistakes(OfNamespace),
                _ => new[] { $"No rule reads '{key}'." }
            }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<string> Mistakes(Func<string, IEnumerable<string>> nameAsMistakes) =>
        new ListedNames(options, key)
            .SelectMany(nameAsMistakes);

    private IEnumerable<string> OfFullName(string name) =>
        name.Split('.')
            .All(SyntaxFacts.IsValidIdentifier)
                ? Misspelled(
                    name,
                    name.Contains('.') ? SimilarFullNames(name) : SimilarNames(name)
                )
                : new[] { $"'{name}' in '{key}' is no name. Leave out the brackets." };

    private IEnumerable<string> OfName(string name) =>
        SyntaxFacts.IsValidIdentifier(name)
            ? Misspelled(
                name,
                SimilarNames(name)
            )
            : new[] { $"'{name}' in '{key}' is no simple name. Leave out the namespace and the brackets." };

    private IEnumerable<string> OfNamespace(string name) =>
        name.Split('.')
            .All(SyntaxFacts.IsValidIdentifier)
                ? Misspelled(
                    name,
                    SimilarNamespaces(name)
                )
                : new[] { $"'{name}' in '{key}' is no namespace. Write its full name." };

    private IEnumerable<string> Misspelled(string name, IReadOnlyCollection<string> similar) =>
        similar.Contains(name)
            ? Enumerable.Empty<string>()
            : similar.Take(1)
                .Select(actual => $"'{name}' in '{key}' is spelled '{actual}' in the code.");

    private string[] SimilarNames(string name) =>
        key is "eluvion.use_case_interfaces" or "eluvion.storing_types" or "eluvion.stored_types"
            ? compilation.SourceModule
                .ReferencedAssemblySymbols
                .Append(compilation.Assembly)
                .SelectMany(assembly => assembly.TypeNames)
                .Select(known => known.Split('`')[0])
                .Where(known => known.Equals(name, StringComparison.OrdinalIgnoreCase))
                .ToArray()
            : Array.Empty<string>();

    private string[] SimilarFullNames(string name)
    {
        var simpleName = name.Split('.')
            .Last();
        return compilation.SourceModule
            .ReferencedAssemblySymbols
            .Append(compilation.Assembly)
            .Where(assembly => assembly.TypeNames.Contains(simpleName, StringComparer.OrdinalIgnoreCase))
            .SelectMany(assembly => new DeclaredSymbols(assembly.GlobalNamespace))
            .Select(symbol => symbol.ToDisplayString(fullName))
            .Where(known => known.Equals(name, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    private string[] SimilarNamespaces(string name) =>
        name.Split('.')
            .Aggregate(
                new[] { compilation.GlobalNamespace },
                (spaces, part) =>
                    spaces.SelectMany(space => space.GetNamespaceMembers())
                        .Where(space => space.Name.Equals(part, StringComparison.OrdinalIgnoreCase))
                        .ToArray()
            ).Select(space => space.ToDisplayString())
            .ToArray();
}
