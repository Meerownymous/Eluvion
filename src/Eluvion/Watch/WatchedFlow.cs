namespace Eluvion.Watch;

/// <summary>A flow whose further steps are watched, each passage of theirs kept by the given recording.</summary>
public sealed class WatchedFlow<T>(IFlow<T> origin, IRecording recording) : IFlow<T>
{
    public IAsyncEnumerable<T> Yield(CancellationToken ct = default) => origin.Yield(ct);

    public IFlow<T> Trigger(ITrigger trigger) =>
        new WatchedFlow<T>(
            origin.Trigger(
                new WatchedTrigger(trigger, recording)
            ),
            recording
        );

    public IFlow<T> Effect(IEffect<T> effect) =>
        new WatchedFlow<T>(
            origin.Effect(
                new WatchedEffect<T>(effect, recording)
            ),
            recording
        );

    public IFlow<TNext> Craft<TNext>(ICraft<T, TNext> craft) =>
        new WatchedFlow<TNext>(
            origin.Craft(
                new WatchedCraft<T, TNext>(craft, recording)
            ),
            recording
        );
}
