namespace Eluvion.Reversible;

/// <summary>A reached value made of a value and its reversal.</summary>
public sealed class AsReachedValue<T>(T value, ITrigger reversal) : IReachedValue<T>
{
    public T Value() => value;

    public ITrigger Reversal() => reversal;
}
