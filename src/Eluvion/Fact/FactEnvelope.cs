namespace Eluvion.Fact;

/// <summary>A fact delegating to the given fact.</summary>
public abstract class FactEnvelope<TIn>(IFact<TIn> origin) : IFact<TIn>
{
    /// <summary>A fact delegating to the given function, described by the given text.</summary>
    public FactEnvelope(Func<TIn, bool> holds, string description) : this(
        new AsFact<TIn>(holds, description)
    )
    { }

    public bool Holds(TIn ipt) => origin.Holds(ipt);

    public string Description() => origin.Description();
}
