using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed whose value the given async function gives.</summary>
public sealed class AsSeed<TSeed>(Func<Task<TSeed>> seed) : ISeed<TSeed>
{
    /// <summary>A seed whose value is the result of the given task.</summary>
    public AsSeed(Task<TSeed> seed) : this(() => seed)
    { }

    /// <summary>A seed holding the given fixed value.</summary>
    public AsSeed(TSeed seed) : this(() => Task.FromResult(seed))
    { }

    /// <summary>A seed whose value the given synchronous function gives.</summary>
    public AsSeed(Func<TSeed> seed) : this(() => Task.FromResult(seed()))
    { }

    /// <summary>A seed whose value the given scalar gives.</summary>
    public AsSeed(IScalar<TSeed> seed) : this(() => Task.FromResult(seed.Value()))
    { }

    public async Task<TSeed> Yield() => await seed();

    public ISeed<TSeed> Trigger(ITrigger trigger) =>
        new SeedLink<TSeed>(this, trigger);

    public ISeed<TSeed> Effect(IEffect<TSeed> effect) =>
        new SeedLink<TSeed>(this, effect);

    public ISeed<TNewSpawn> Craft<TNewSpawn>(ICraft<TSeed, TNewSpawn> craft) =>
        new CraftedSeed<TSeed, TNewSpawn>(this, craft);
}

public static partial class SeedSmarts
{
    /// <summary>A seed holding this value.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this TSeed seed) => new AsSeed<TSeed>(seed);

    /// <summary>A seed whose value is the result of this task.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Task<TSeed> seed) => new AsSeed<TSeed>(seed);

    /// <summary>A seed whose value this function gives.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<TSeed> seed) => new AsSeed<TSeed>(seed);

    /// <summary>A seed whose value this async function gives.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<Task<TSeed>> seed) => new AsSeed<TSeed>(seed);

    /// <summary>A seed whose value this scalar gives.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this IScalar<TSeed> seed) => new AsSeed<TSeed>(seed);
}