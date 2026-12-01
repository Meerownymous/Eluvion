namespace Eluvion.Misc;

/// <summary>Null arrived from outside the library, where a value was expected.</summary>
public sealed class NullArrivedException(Type expected) : Exception(
    $"Null arrived where a {expected.Name} was expected."
);
