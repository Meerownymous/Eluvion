namespace Eluvion.Snippers.Boilerplate;

/// <summary>Single value taken from the code.</summary>
public interface IScalar<out T>
{
    /// <summary>The value.</summary>
    T Value();
}
