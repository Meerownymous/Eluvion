namespace Eluvion.Fact;

/// <summary>A fact asked through a function and described by the given text.</summary>
public sealed class AsFact<TIn>(Func<TIn, bool> holds, string description) : FactEnvelope<TIn>(holds, description)
{
    /// <summary>A fact asked through the given function and described by the name of its class.</summary>
    public AsFact(Func<TIn, bool> holds) : this(holds, nameof(AsFact<TIn>))
    { }
}
