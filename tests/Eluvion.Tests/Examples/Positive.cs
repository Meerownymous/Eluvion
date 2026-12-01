using Eluvion.Fact;

namespace Eluvion.Tests.Examples;

/// <summary>A fact that holds where the number it is asked about is above nought.</summary>
public sealed class Positive() : FactEnvelope<int>(number => number > 0, nameof(Positive))
{ }
