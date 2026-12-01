using System.Runtime.CompilerServices;
using Eluvion.Fact;

namespace Eluvion.Flow;

/// <summary>
/// A flow spawning the values a fact holds for and leaving out the rest. It is a Select: every
/// value the origin spawned goes in and nought or one comes out, so the count carries the
/// decision. The fact is asked per value at yield time, not while the chain is built, and a
/// fact that holds for nothing leaves an empty flow.
/// </summary>
public sealed class Matching<T>(IFlow<T> origin, IFact<T> fact) : IFlow<T>
{
    /// <summary>A flow spawning the values the given condition holds for.</summary>
    public Matching(IFlow<T> origin, Func<T, bool> holds) : this(origin, new AsFact<T>(holds))
    { }

    public async IAsyncEnumerable<T> Yield([EnumeratorCancellation] CancellationToken ct = default)
    {
        await foreach (var spawned in origin.Yield(ct))
            if (fact.Holds(spawned))
                yield return spawned;
    }

    public IFlow<T> Trigger(ITrigger trigger) => new FlowLink<T>(this, trigger);

    public IFlow<T> Effect(IEffect<T> effect) => new FlowLink<T>(this, effect);

    public IFlow<TNewSpawn> Craft<TNewSpawn>(ICraft<T, TNewSpawn> craft) =>
        new CraftedFlow<T, TNewSpawn>(this, craft);
}

public static partial class FlowSmarts
{
    /// <summary>This flow narrowed to the values the given fact holds for.</summary>
    public static IFlow<T> Matching<T>(this IFlow<T> origin, IFact<T> fact) =>
        new Matching<T>(origin, fact);

    /// <summary>This flow narrowed to the values the given condition holds for.</summary>
    public static IFlow<T> Matching<T>(this IFlow<T> origin, Func<T, bool> holds) =>
        new Matching<T>(origin, holds);
}
