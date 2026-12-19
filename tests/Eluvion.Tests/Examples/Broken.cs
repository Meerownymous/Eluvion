using Eluvion.Effect;

namespace Eluvion.Tests.Examples;

/// <summary>An effect that always throws the given failure.</summary>
public sealed class Broken<T>(Exception cause) : EffectEnvelope<T>(
    new Action<T>(_ => throw cause)
)
{ }
