namespace Eluvion.Craft;

/// <summary>A craft with a trigger fired ahead of it.</summary>
public sealed class CraftAfterTrigger<TIn, TOut>(ITrigger origin, ICraft<TIn, TOut> craft) : CraftEnvelope<TIn, TOut>(
    origin.Craft(craft)
)
{
    /// <summary>A function crafting after a trigger fired.</summary>
    public CraftAfterTrigger(ITrigger origin, Func<TIn, TOut> valueAsCrafted) : this(origin, new AsCraft<TIn, TOut>(valueAsCrafted))
    { }

    /// <summary>An async function crafting after a trigger fired.</summary>
    public CraftAfterTrigger(ITrigger origin, Func<TIn, Task<TOut>> valueAsCrafted) : this(origin, new AsCraft<TIn, TOut>(valueAsCrafted))
    { }
}
