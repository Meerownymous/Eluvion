using Eluvion.Effect;
using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>A count to open on a seed, acting with one effect where it holds the bound of values or more, and another otherwise.</summary>
public sealed class AtLeastOpening<T>(int bound, IEffect<IEnumerable<T>> onMet, IEffect<IEnumerable<T>> onShort)
    : IOpening<ISeed<IEnumerable<T>>, ISeed<IEnumerable<T>>>
{
    public ISeed<IEnumerable<T>> Plain(ISeed<IEnumerable<T>> origin) =>
        origin.Effect(
            new AtLeast<T>(bound, onMet, onShort)
        );

    public ISeed<IEnumerable<T>> Watched(ISeed<IEnumerable<T>> origin, IRecording recording) =>
        new AtLeastOpening<T>(
            bound,
            new WatchedEffect<IEnumerable<T>>(onMet, recording),
            new WatchedEffect<IEnumerable<T>>(onShort, recording)
        ).Plain(
            new WatchedSeed<IEnumerable<T>>(origin, recording)
        );
}
