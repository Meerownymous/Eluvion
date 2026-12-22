using Eluvion.Craft;

namespace Eluvion.Effect;

/// <summary>An effect that tries again where the given effect throws, until the last attempt throws on; a cancellation ends it at once.</summary>
public sealed class Retrying<T>(IEffect<T> effect, int attempts) : EffectEnvelope<T>(
    new CraftAsEffect<T, T>(
        new Retrying<T, T>(
            new Unchanged<T>(effect),
            attempts
        )
    )
)
{ }
