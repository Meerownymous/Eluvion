using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>A set of the library's own interfaces, as a compilation knows them.</summary>
public interface IPrimitives
{
    /// <summary>Whether the given symbol is one of them, whatever it was built with.</summary>
    bool Holds(Compilation compilation, ITypeSymbol given);
}
