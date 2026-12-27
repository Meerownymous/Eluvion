using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>A reversible section with a trigger as its next step, which has nothing to take back.</summary>
public sealed class TriggerReversibleSeed<TOrigin, T>(IReversibleSeed<TOrigin, T> origin, ITrigger trigger) : ReversibleSeedEnvelope<TOrigin, T>(
    origin.Effect(
        new AsEffect<T>(trigger)
    )
);
