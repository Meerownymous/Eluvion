namespace Eluvion.Fact;

/// <summary>A fact asked through the given function, described by the given text.</summary>
public sealed class AsFact<TIn>(Func<TIn, bool> holds, string description) : IFact<TIn>
{
    /// <summary>A fact asked through the given function, described by this class's own name.</summary>
    public AsFact(Func<TIn, bool> holds) : this(holds, nameof(AsFact<TIn>))
    { }

    public bool Holds(TIn ipt) => holds(ipt);

    public string Description() => description;
}
