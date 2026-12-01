namespace Eluvion.Effect;

/// <summary>A fact about the value did not hold, so the run broke where it was asked.</summary>
public sealed class BrokenFactException(string description) : Exception(
    $"The fact '{description}' does not hold."
);
