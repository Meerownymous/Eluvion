namespace Eluvion.Reversible;

/// <summary>A reversal that threw, carrying the value its section was entered with.</summary>
public sealed class ReversalFailure<T>(T origin, Exception cause)
{
    /// <summary>The value the section was entered with.</summary>
    public T Origin { get; } = origin;

    /// <summary>What the reversal threw.</summary>
    public Exception Cause { get; } = cause;
}
