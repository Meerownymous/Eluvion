namespace Eluvion;

/// <summary>Refusal that tells the caller its reason.</summary>
public interface IRefusal
{
    /// <summary>What the refusal is about, as a text or an object for the caller.</summary>
    object Content();
}
