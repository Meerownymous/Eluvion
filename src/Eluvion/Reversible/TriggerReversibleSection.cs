using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>A reversible section with a trigger as its next step, which has nothing to take back.</summary>
public sealed class TriggerReversibleSection<TOrigin, T, TOutcome>(IReversibleSection<TOrigin, T, TOutcome> origin, ITrigger trigger) : ReversibleSectionEnvelope<TOrigin, T, TOutcome>(
    origin.Effect(
        new AsEffect<T>(trigger)
    )
);
