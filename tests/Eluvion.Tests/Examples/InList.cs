using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>An effect that collects its input in the given list.</summary>
public sealed class InList<T>(IList<T> collected) : EffectEnvelope<T>(collected.Add)
{ }
