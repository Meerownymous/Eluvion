namespace Eluvion.Watch;

/// <summary>A seed whose further steps are watched, each passage of theirs kept by the given recording.</summary>
public sealed class WatchedSeed<T>(ISeed<T> origin, IRecording recording) : ISeed<T>
{
    public Task<T> Yield() => origin.Yield();

    public ISeed<T> Trigger(ITrigger trigger) =>
        new WatchedSeed<T>(
            origin.Trigger(
                new WatchedTrigger(trigger, recording)
            ),
            recording
        );

    public ISeed<T> Effect(IEffect<T> effect) =>
        new WatchedSeed<T>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording)
            ),
            recording
        );

    public ISeed<TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new WatchedSeed<TNext>(
            origin.Craft(
                new WatchedCraft<T, TNext>(craft, recording)
            ),
            recording
        );

    public TOpened Opened<TOpened>(IOpening<ISeed<T>, TOpened> opening) => opening.Watched(origin, recording);
}
