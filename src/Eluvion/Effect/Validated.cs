using Eluvion.Fact;

namespace Eluvion.Effect;

/// <summary>An effect that asks facts about the value in their order and breaks the run at the first that does not hold.</summary>
public sealed class Validated<T>(params IFact<T>[] facts) : EffectEnvelope<T>(value =>
{
    foreach (var fact in facts)
        if (fact.Holds(value) is false)
            throw new UnfulfilledFactException(fact.Description());
})
{
    /// <summary>An effect breaking the run at the first of the given conditions that does not hold.</summary>
    public Validated(params Func<T, bool>[] conditions) : this(
        Array.ConvertAll<Func<T, bool>, IFact<T>>(conditions, condition => new AsFact<T>(condition))
    )
    { }
}
