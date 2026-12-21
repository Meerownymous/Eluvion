using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed whose value the given async function gives.</summary>
public sealed class AsSeed<TSeed>(Func<Task<TSeed>> value) : ISeed<TSeed>
{
    /// <summary>A seed whose value is the result of the given task.</summary>
    public AsSeed(Task<TSeed> task) : this(() => task)
    { }

    /// <summary>A seed holding the given fixed value.</summary>
    public AsSeed(TSeed value) : this(() => Task.FromResult(value))
    { }

    /// <summary>A seed whose value the given synchronous function gives.</summary>
    public AsSeed(Func<TSeed> value) : this(() => Task.FromResult(value()))
    { }

    /// <summary>A seed whose value the given scalar gives.</summary>
    public AsSeed(IScalar<TSeed> scalar) : this(() => Task.FromResult(scalar.Value()))
    { }

    /// <summary>A seed whose value is the outcome of the given use case.</summary>
    public AsSeed(IUseCase<TSeed> useCase) : this(() => useCase.Yield())
    { }

    public async Task<TSeed> Yield() => await value();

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
    public static ISeed<TSeed> AsSeed<TSeed>(this TSeed value) => new AsSeed<TSeed>(value);

    /// <summary>A seed whose value is the result of this task.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Task<TSeed> task) => new AsSeed<TSeed>(task);

    /// <summary>A seed whose value this function gives.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<TSeed> value) => new AsSeed<TSeed>(value);

    /// <summary>A seed whose value this async function gives.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this Func<Task<TSeed>> value) => new AsSeed<TSeed>(value);

    /// <summary>A seed whose value this scalar gives.</summary>
    public static ISeed<TSeed> AsSeed<TSeed>(this IScalar<TSeed> scalar) => new AsSeed<TSeed>(scalar);

    /// <summary>A seed whose value is the outcome of this use case.</summary>
    public static ISeed<TOutcome> AsSeed<TOutcome>(this IUseCase<TOutcome> useCase) => new AsSeed<TOutcome>(useCase);
}