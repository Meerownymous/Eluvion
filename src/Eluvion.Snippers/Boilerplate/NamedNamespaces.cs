using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Namespace with the full name below a root, or nothing if there is none.</summary>
public sealed class NamedNamespaces(INamespaceSymbol root, string name) : IEnumerable<INamespaceSymbol>
{
    public IEnumerator<INamespaceSymbol> GetEnumerator() =>
        name.Split('.')
            .Aggregate(
                Enumerable.Repeat(root, 1),
                (spaces, part) =>
                    spaces.SelectMany(space => space.GetNamespaceMembers())
                        .Where(space => space.Name == part)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
