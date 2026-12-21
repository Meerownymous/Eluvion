namespace Eluvion.Watch;

/// <summary>
/// A reversible section opened on a watched seed, whose further steps and reversals are watched by the given recording.
/// </summary>
public sealed class WatchedReversibleSeed<TOrigin, T>(IReversibleSeed<TOrigin, T> origin, IRecording recording)
    : IReversibleSeed<TOrigin, T>
{
    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect) =>
        new WatchedReversibleSeed<TOrigin, T>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording)
            ),
            recording
        );

    public IReversibleSeed<TOrigin, T> Effect(IEffect<T> effect, IEffect<T> reversal) =>
        new WatchedReversibleSeed<TOrigin, T>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording),
                new WatchedEffect<T>(reversal, recording)
            ),
            recording
        );

    public IReversibleSeed<TOrigin, TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new WatchedReversibleSeed<TOrigin, TNext>(
            origin.Craft(
                new WatchedCraft<T, TNext>(craft, recording)
            ),
            recording
        );

    // the section was opened on a watched seed, so the seed it settles into is watched already
    public ISeed<T> Settled() => origin.Settled();
}
