namespace Eluvion.Fact;

/// <summary>Fact made of two functions, one that tells whether it holds and one that describes it.</summary>
public abstract class FactEnvelope<TIn>(Func<TIn, bool> holds, Func<string> description) : IFact<TIn>
{
    /// <summary>Fact that behaves like the given one.</summary>
    public FactEnvelope(IFact<TIn> inner) : this(inner.Holds, inner.Description)
    { }

    /// <summary>Fact made of a function, with the given text as its description.</summary>
    public FactEnvelope(Func<TIn, bool> holds, string description) : this(holds, () => description)
    { }

    public bool Holds(TIn value) => holds(value);

    public string Description() => description();
}
