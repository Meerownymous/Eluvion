using Eluvion.Fact;

namespace Eluvion.Effect;

/// <summary>Effect that checks facts about the value in order and breaks the run at the first one that doesn't hold.</summary>
public sealed class Validated<T>(params IFact<T>[] facts) : EffectEnvelope<T>(value =>
{
    foreach (var fact in facts)
        if (fact.Holds(value) is false)
            throw new UnfulfilledFactException(fact.Description());
})
{
    /// <summary>Effect that breaks the run at the first of the given conditions that doesn't hold.</summary>
    public Validated(params Func<T, bool>[] conditions) : this(
        Array.ConvertAll<Func<T, bool>, IFact<T>>(conditions, condition => new AsFact<T>(condition))
    )
    { }
}
