namespace Eluvion.Effect;

/// <summary>Exception for a fact that doesn't hold for the value, which therefore doesn't pass the step.</summary>
public sealed class UnfulfilledFactException(string description) : Exception($"The fact '{description}' does not hold.");
