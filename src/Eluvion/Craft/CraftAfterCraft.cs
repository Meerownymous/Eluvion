namespace Eluvion.Craft;

/// <summary>A craft that crafts the output of another one further.</summary>
public sealed class CraftAfterCraft<TIn, TMid, TOut>(ICraft<TIn, TMid> origin, ICraft<TMid, TOut> craft) : CraftEnvelope<TIn, TOut>(
    origin.Craft(craft)
)
{
    /// <summary>A function crafting the output of a craft further.</summary>
    public CraftAfterCraft(ICraft<TIn, TMid> origin, Func<TMid, TOut> valueAsCrafted) : this(origin, new AsCraft<TMid, TOut>(valueAsCrafted))
    { }

    /// <summary>An async function crafting the output of a craft further.</summary>
    public CraftAfterCraft(ICraft<TIn, TMid> origin, Func<TMid, Task<TOut>> valueAsCrafted) : this(origin, new AsCraft<TMid, TOut>(valueAsCrafted))
    { }
}
