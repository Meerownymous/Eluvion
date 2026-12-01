using Eluvion.Fact;

namespace Eluvion.Effect;

/// <summary>
/// An effect that asks the facts about the value it is given, in the order it was handed them,
/// and breaks the run at the first one that does not hold. Where they all hold, the value
/// travels on unchanged. The facts are asked at every yield, not while the chain is built.
/// </summary>
public sealed class Validated<T>(params IFact<T>[] facts) : EffectEnvelope<T>(ipt =>
{
    foreach (var fact in facts)
        if (fact.Holds(ipt) is false)
            throw new UnfulfilledFactException(fact.Description());
})
{
    /// <summary>An effect breaking the run at the first of the given conditions that does not hold.</summary>
    public Validated(params Func<T, bool>[] conditions) : this(
        Array.ConvertAll<Func<T, bool>, IFact<T>>(conditions, condition => new AsFact<T>(condition))
    )
    { }
}
