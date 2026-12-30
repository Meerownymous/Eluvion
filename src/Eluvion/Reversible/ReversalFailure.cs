namespace Eluvion.Reversible;

/// <summary>Reversal that threw, with the value its section started with.</summary>
public sealed record ReversalFailure<T>(T Origin, Exception Cause);
