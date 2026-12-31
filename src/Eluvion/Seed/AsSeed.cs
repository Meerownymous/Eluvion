using System.Runtime.CompilerServices;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Seed with the value the given cancellable async function returns.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class AsSeed<TSeed>(Func<CancellationToken, Task<TSeed>> value) : ISeed<TSeed>
{
    /// <summary>Seed with the value the given async function returns.</summary>
    public AsSeed(Func<Task<TSeed>> value) : this(_ => value())
    { }

    /// <summary>Seed with the result of the given task.</summary>
    public AsSeed(Task<TSeed> task) : this(() => task)
    { }

    /// <summary>Seed with the given fixed value.</summary>
    public AsSeed(TSeed value) : this(() => Task.FromResult(value))
    { }

    /// <summary>Seed with the value the given synchronous function returns.</summary>
    public AsSeed(Func<TSeed> value) : this(async () => await Task.FromResult(value()))
    { }

    /// <summary>Seed with the value of the given scalar.</summary>
    public AsSeed(IScalar<TSeed> scalar) : this(async () => await Task.FromResult(scalar.Value()))
    { }

    public async Task<TSeed> Yield(CancellationToken cancel = default)
    {
        cancel.ThrowIfCancellationRequested();
        return await value(cancel);
    }

    public ISeed<TSeed> Trigger(ITrigger trigger) =>
        new SeedLink<TSeed>(this, trigger);

    public ISeed<TSeed> Effect(IEffect<TSeed> effect) =>
        new SeedLink<TSeed>(this, effect);

    public ISeed<TNewSpawn> Craft<TNewSpawn>(ICraft<TSeed, TNewSpawn> craft) =>
        new CraftedSeed<TSeed, TNewSpawn>(this, craft);

    public TOpened Opened<TOpened>(IOpening<ISeed<TSeed>, TOpened> opening) => opening.Opened(this, new Unextending());
}

public static partial class SeedSmarts
{
    /// <summary>Seed with this value.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this TSeed value) => new AsSeed<TSeed>(value);

    /// <summary>Seed with the result of this task.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Task<TSeed> task) => new AsSeed<TSeed>(task);

    /// <summary>Seed with the value this function returns.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<TSeed> value) => new AsSeed<TSeed>(value);

    /// <summary>Seed with the value this async function returns.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<Task<TSeed>> value) => new AsSeed<TSeed>(value);

    /// <summary>Seed with the value this cancellable async function returns.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<CancellationToken, Task<TSeed>> value) => new AsSeed<TSeed>(value);

    /// <summary>Seed with the value of this scalar.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this IScalar<TSeed> scalar) => new AsSeed<TSeed>(scalar);
}