using Eluvion.Craft;

namespace Eluvion.Effect;

/// <summary>Effect that tries again if the given one throws, until the last attempt fails or the run is cancelled.</summary>
public sealed class Retrying<T>(IEffect<T> effect, int attempts) : EffectEnvelope<T>(
    new CraftAsEffect<T, T>(
        new Retrying<T, T>(
            new Unchanged<T>(effect),
            attempts
        )
    )
)
{ }
