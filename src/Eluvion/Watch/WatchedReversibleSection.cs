namespace Eluvion.Watch;

/// <summary>
/// A reversible section opened on a watched section, whose further steps and reversals are watched by the given recording.
/// </summary>
public sealed class WatchedReversibleSection<TOrigin, T, TOutcome>(
    IReversibleSection<TOrigin, T, TOutcome> origin,
    IRecording recording
) : IReversibleSection<TOrigin, T, TOutcome>
{
    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect) =>
        new WatchedReversibleSection<TOrigin, T, TOutcome>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording)
            ),
            recording
        );

    public IReversibleSection<TOrigin, T, TOutcome> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new WatchedReversibleSection<TOrigin, T, TOutcome>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording),
                new WatchedEffect<T>(reversal, recording)
            ),
            recording
        );

    public IReversibleSection<TOrigin, TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new WatchedReversibleSection<TOrigin, TNext, TOutcome>(
            origin.Craft(
                new WatchedCraft<T, TNext>(craft, recording)
            ),
            recording
        );

    // the section was opened on a watched section, so the section it settles into is watched already
    public ISection<T, TOutcome> Settled() => origin.Settled();
}
