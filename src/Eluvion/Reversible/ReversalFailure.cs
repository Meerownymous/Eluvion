namespace Eluvion.Reversible;

/// <summary>A reversal that threw, carrying the value its section was entered with.</summary>
public sealed record ReversalFailure<T>(T Origin, Exception Cause);
