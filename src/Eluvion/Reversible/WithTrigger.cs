using Eluvion.Effect;

namespace Eluvion.Reversible;

/// <summary>A section with the given trigger as its next step, which has nothing to take back.</summary>
public sealed class WithTrigger<TOrigin, T>(IReversible<TOrigin, T> section, ITrigger trigger)
    : ReversibleEnvelope<TOrigin, T>(section.Effect(new AsEffect<T>(trigger)))
{ }
