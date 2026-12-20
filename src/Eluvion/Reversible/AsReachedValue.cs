namespace Eluvion.Reversible;

/// <summary>A reached value made of a value and its reversal.</summary>
public sealed class AsReachedValue<T>(T value, ITrigger reversal) : ReachedValueEnvelope<T>(
    () => value,
    () => reversal
);
