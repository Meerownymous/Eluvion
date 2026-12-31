using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>Fields and properties that others can read on an object, without the inherited ones.</summary>
public sealed class HandedOutValues(INamedTypeSymbol symbol) : IEnumerable<(string Name, ITypeSymbol Symbol)>
{
    public IEnumerator<(string Name, ITypeSymbol Symbol)> GetEnumerator() =>
        symbol.GetMembers()
            .Where(member =>
                !member.IsStatic
                && !new IsHidden(member)
                    .Holds()
            ).SelectMany(member =>
                member switch
                {
                    IFieldSymbol field => new[] { (field.Name, field.Type) },
                    IPropertySymbol property => new[] { (property.Name, property.Type) },
                    _ => Enumerable.Empty<(string, ITypeSymbol)>()
                }
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
