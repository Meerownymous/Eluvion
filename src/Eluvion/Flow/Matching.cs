using Eluvion.Fact;

namespace Eluvion.Flow;

/// <summary>A flow spawning the values that a fact holds for, and leaving out the rest.</summary>
public sealed class Matching<T>(IFlow<T> inner, IFact<T> fact) : FlowEnvelope<T>(
    inner.Opened(
        new MatchingOpening<T>(fact)
    )
)
{
    /// <summary>A flow spawning the values the given condition holds for.</summary>
    public Matching(IFlow<T> inner, Func<T, bool> holds) : this(inner, new AsFact<T>(holds))
    { }
}

public static partial class FlowSmarts
{
    /// <summary>This flow narrowed to the values the given fact holds for.</summary>
    public static IFlow<T> Matching<T>(this IFlow<T> origin, IFact<T> fact) =>
        origin.Opened(new MatchingOpening<T>(fact));

    /// <summary>This flow narrowed to the values the given condition holds for.</summary>
    public static IFlow<T> Matching<T>(this IFlow<T> origin, Func<T, bool> holds) =>
        origin.Opened(
            new MatchingOpening<T>(
                new AsFact<T>(holds)
            )
        );
}
