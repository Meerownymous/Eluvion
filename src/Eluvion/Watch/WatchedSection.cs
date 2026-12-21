namespace Eluvion.Watch;

/// <summary>
/// A section opened on a watched seed, whose further steps are watched, each passage of theirs kept by the given recording.
/// </summary>
public sealed class WatchedSection<T, TOutcome>(ISection<T, TOutcome> origin, IRecording recording) : ISection<T, TOutcome>
{
    public ISection<T, TOutcome> Effect(IEffect<T> effect) =>
        new WatchedSection<T, TOutcome>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording)
            ),
            recording
        );

    public ISection<T, TOutcome> Trigger(ITrigger trigger) =>
        new WatchedSection<T, TOutcome>(
            origin.Trigger(
                new WatchedTrigger(trigger, recording)
            ),
            recording
        );

    public ISection<TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new WatchedSection<TNext, TOutcome>(
            origin.Craft(
                new WatchedCraft<T, TNext>(craft, recording)
            ),
            recording
        );

    // the section was opened on a watched seed, so the seed it settles into is watched already
    public ISeed<TOutcome> Settled(ICraft<T, TOutcome> outcome) =>
        origin.Settled(
            new WatchedCraft<T, TOutcome>(outcome, recording)
        );

    public TOpened Opened<TOpened>(IOpening<ISection<T, TOutcome>, TOpened> opening) =>
        opening.Watched(origin, recording);
}
