namespace Eluvion;

/// <summary>One of the refusals that apps have in common.</summary>
public interface IRefusal
{
    /// <summary>What the refusal is about, as a text or an object for the caller.</summary>
    object Content();
}
