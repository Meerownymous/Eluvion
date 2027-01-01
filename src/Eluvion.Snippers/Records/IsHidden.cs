using Microsoft.CodeAnalysis;
using Snippers.Boilerplate;

namespace Eluvion.Snippers.Records;

/// <summary>Whether only the class itself and its subclasses can use the member.</summary>
public sealed class IsHidden(ISymbol member) : FactEnvelope(() =>
    member.DeclaredAccessibility is Accessibility.Private or Accessibility.Protected or Accessibility.ProtectedAndInternal
);
