using Eluvion.Fact;

namespace Eluvion.Tests.Examples;

/// <summary>Fact that holds for a number above zero.</summary>
public sealed class Positive() : FactEnvelope<int>(number => number > 0, nameof(Positive))
{ }
