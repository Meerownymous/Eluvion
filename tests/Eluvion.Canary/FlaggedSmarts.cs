namespace Eluvion.Canary;

/// <summary>The breach of the rule for smarts, which speaks in an extension method alone.</summary>
public static class FlaggedSmarts
{
    /// <summary>ELV14.</summary>
    public static Task<string> Ran(this ISeed<string> seed) => seed.Yield();
}
