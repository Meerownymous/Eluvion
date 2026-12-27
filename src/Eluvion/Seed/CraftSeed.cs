using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>A seed with its value crafted.</summary>
public sealed class CraftSeed<T, TCrafted>(ISeed<T> origin, ICraft<T, TCrafted> craft) : SeedEnvelope<TCrafted>(
    origin.Craft(craft)
)
{
    /// <summary>A seed with its value crafted by a function.</summary>
    public CraftSeed(ISeed<T> origin, Func<T, TCrafted> valueAsCrafted) : this(origin, new AsCraft<T, TCrafted>(valueAsCrafted))
    { }

    /// <summary>A seed with its value crafted by an async function.</summary>
    public CraftSeed(ISeed<T> origin, Func<T, Task<TCrafted>> valueAsCrafted) : this(origin, new AsCraft<T, TCrafted>(valueAsCrafted))
    { }
}
