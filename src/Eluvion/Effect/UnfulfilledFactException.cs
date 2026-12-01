namespace Eluvion.Effect;

/// <summary>A fact about the value did not hold, so the value did not pass the step that asked it.</summary>
public sealed class UnfulfilledFactException(string description) : Exception(
    $"The fact '{description}' does not hold."
);
