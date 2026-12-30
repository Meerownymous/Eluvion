namespace Eluvion.Fact;

/// <summary>Fact made of a function, with the given text as its description.</summary>
public sealed class AsFact<TIn>(Func<TIn, bool> holds, string description) : FactEnvelope<TIn>(holds, description)
{
    /// <summary>Fact made of a function, with the name of its class as its description.</summary>
    public AsFact(Func<TIn, bool> holds) : this(holds, nameof(AsFact<TIn>))
    { }
}
