namespace Eluvion.Reversible;

/// <summary>A reached value that gives itself and its reversal through two functions.</summary>
public abstract class ReachedValueEnvelope<T>(Func<T> value, Func<ITrigger> reversal) : IReachedValue<T>
{
    /// <summary>A reached value delegating to another one.</summary>
    public ReachedValueEnvelope(IReachedValue<T> inner) : this(inner.Value, inner.Reversal)
    { }

    public T Value() => value();

    public ITrigger Reversal() => reversal();
}
