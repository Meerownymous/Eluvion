using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>A reversible section with a trigger as its next step, which has nothing to take back.</summary>
public sealed class TriggerReversible<TOrigin, T>(IReversible<TOrigin, T> origin, ITrigger trigger) : ReversibleEnvelope<TOrigin, T>(
    origin.Effect(
        new AsEffect<T>(trigger)
    )
);
