namespace Eluvion.Reversible;

/// <summary>A value that a reversible section has reached, with the way back from it.</summary>
public interface IReachedValue<T>
{
    /// <summary>The value itself.</summary>
    T Value();

    /// <summary>The trigger that takes back what the section did up to this value.</summary>
    ITrigger Reversal();
}
