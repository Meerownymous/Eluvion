using Eluvion.Seed;

namespace Eluvion.Watch;

/// <summary>A seed yielding what another one yields, with a watch noting the deeds of the steps.</summary>
public sealed class Watched<T>(ISeed<T> inner, IEffect<Passage> watch)
    : SeedEnvelope<T>(() => Watching.During(watch, inner.Yield))
{
    /// <summary>A seed yielding what the given function gives, its steps watched.</summary>
    public Watched(Func<Task<T>> value, IEffect<Passage> watch) : this(
        new AsSeed<T>(value),
        watch
    )
    { }
}
