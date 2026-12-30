using Eluvion.Fact;

namespace Eluvion.Flow;

/// <summary>Flow that spawns only the values that a fact holds for.</summary>
public sealed class Matching<T>(IFlow<T> inner, IFact<T> fact) : FlowEnvelope<T>(
    inner.Opened(
        new MatchingOpening<T>(fact)
    )
)
{
    /// <summary>Flow that spawns only the values that the given condition holds for.</summary>
    public Matching(IFlow<T> inner, Func<T, bool> holds) : this(inner, new AsFact<T>(holds))
    { }
}

public static partial class FlowSmarts
{
    /// <summary>This flow with only the values that the given fact holds for.</summary>
    public static IFlow<T> Matching<T>(this IFlow<T> origin, IFact<T> fact) =>
        origin.Opened(new MatchingOpening<T>(fact));

    /// <summary>This flow with only the values that the given condition holds for.</summary>
    public static IFlow<T> Matching<T>(this IFlow<T> origin, Func<T, bool> holds) =>
        origin.Opened(
            new MatchingOpening<T>(
                new AsFact<T>(holds)
            )
        );
}
