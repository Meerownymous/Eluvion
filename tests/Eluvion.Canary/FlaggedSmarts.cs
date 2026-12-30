namespace Eluvion.Canary;

/// <summary>Violation of the rule for smarts, which only applies to extension methods.</summary>
public static class FlaggedSmarts
{
    /// <summary>ELV14.</summary>
    public static Task<string> Ran(this ISeed<string> seed) => seed.Yield();
}
