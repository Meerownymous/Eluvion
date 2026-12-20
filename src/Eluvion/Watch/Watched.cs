using Eluvion.Seed;

namespace Eluvion.Watch;

/// <summary>
/// A seed yielding what another one yields, while every step built on an envelope hands its deeds to a watch.
/// </summary>
public sealed class Watched<T>(ISeed<T> inner, IEffect<Passage> watch)
    : SeedEnvelope<T>(() => Watching.During(watch, inner.Yield))
{
    /// <summary>A seed yielding what the given run yields, its steps watched.</summary>
    public Watched(Func<Task<T>> run, IEffect<Passage> watch) : this(
        new AsSeed<T>(run),
        watch
    )
    { }
}
