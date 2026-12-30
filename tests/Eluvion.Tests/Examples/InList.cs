using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>Effect that collects its input in the given list.</summary>
public sealed class InList<T>(IList<T> collected) : EffectEnvelope<T>(collected.Add)
{ }
