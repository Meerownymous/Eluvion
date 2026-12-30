namespace Eluvion.Reversible;

/// <summary>Reached value made of two functions, one for the value and one for its reversal.</summary>
public abstract class ReachedValueEnvelope<T>(Func<T> value, Func<ITrigger> reversal) : IReachedValue<T>
{
    /// <summary>Reached value that behaves like the given one.</summary>
    public ReachedValueEnvelope(IReachedValue<T> inner) : this(inner.Value, inner.Reversal)
    { }

    public T Value() => value();

    public ITrigger Reversal() => reversal();
}
