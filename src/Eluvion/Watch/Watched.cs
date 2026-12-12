using Eluvion.Seed;

namespace Eluvion.Watch;

/// <summary>
/// A seed yielding what the given seed yields, while every step built on an envelope hands the given
/// watch a passage for each deed it does. Outside the yield, the steps hand nothing to anyone.
/// </summary>
public sealed class Watched<T>(ISeed<T> seed, IEffect<Passage> watch)
    : SeedEnvelope<T>(() => Watching.During(watch, seed.Yield))
{
    /// <summary>A seed yielding what the given run yields, its steps watched by the given watch.</summary>
    public Watched(Func<Task<T>> run, IEffect<Passage> watch) : this(
        new AsSeed<T>(run),
        watch
    )
    { }
}
