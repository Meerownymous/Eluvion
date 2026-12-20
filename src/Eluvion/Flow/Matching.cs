using System.Runtime.CompilerServices;
using Eluvion.Fact;

namespace Eluvion.Flow;

/// <summary>A flow spawning the values that a fact holds for, and leaving out the rest.</summary>
public sealed class Matching<T>(IFlow<T> inner, IFact<T> fact)
    : FlowEnvelope<T>(ct => Matched(inner, fact, ct))
{
    /// <summary>A flow spawning the values the given condition holds for.</summary>
    public Matching(IFlow<T> inner, Func<T, bool> holds) : this(
        inner,
        new AsFact<T>(holds)
    )
    { }

    private static async IAsyncEnumerable<T> Matched(
        IFlow<T> inner, IFact<T> fact, [EnumeratorCancellation] CancellationToken ct
    )
    {
        await foreach (var spawned in inner.Yield(ct))
            if (fact.Holds(spawned))
                yield return spawned;
    }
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
