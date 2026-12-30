namespace Eluvion.Misc;

/// <summary>Exception for a null that came from outside the library where a value was expected.</summary>
public sealed class NullArrivedException(Type expected) : Exception($"Null arrived where a {expected.Name} was expected.");
