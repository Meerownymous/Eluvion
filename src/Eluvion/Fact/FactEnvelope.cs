namespace Eluvion.Fact;

/// <summary>A fact that holds and describes itself through two functions.</summary>
public abstract class FactEnvelope<TIn>(Func<TIn, bool> holds, Func<string> description) : IFact<TIn>
{
    /// <summary>A fact delegating to another one.</summary>
    public FactEnvelope(IFact<TIn> inner) : this(inner.Holds, inner.Description)
    { }

    /// <summary>A fact asked through a function and described by the given text.</summary>
    public FactEnvelope(Func<TIn, bool> holds, string description) : this(holds, () => description)
    { }

    public bool Holds(TIn value) => holds(value);

    public string Description() => description();
}
