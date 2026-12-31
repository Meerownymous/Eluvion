namespace Eluvion;

/// <summary>Refusal whose kind says enough to answer it the same way everywhere.</summary>
public interface IRefusal
{
    /// <summary>What the refusal is about, as a text or an object for the caller.</summary>
    object Content();
}
