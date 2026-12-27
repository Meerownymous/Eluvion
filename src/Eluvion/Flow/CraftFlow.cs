using Eluvion.Craft;

namespace Eluvion.Flow;

/// <summary>A flow with every value crafted.</summary>
public sealed class CraftFlow<T, TSpawned>(IFlow<T> origin, ICraft<T, TSpawned> craft) : FlowEnvelope<TSpawned>(
    origin.Craft(craft)
)
{
    /// <summary>A flow with every value crafted by a function.</summary>
    public CraftFlow(IFlow<T> origin, Func<T, TSpawned> valueAsCrafted) : this(origin, new AsCraft<T, TSpawned>(valueAsCrafted))
    { }

    /// <summary>A flow with every value crafted by an async function.</summary>
    public CraftFlow(IFlow<T> origin, Func<T, Task<TSpawned>> valueAsCrafted) : this(origin, new AsCraft<T, TSpawned>(valueAsCrafted))
    { }
}
