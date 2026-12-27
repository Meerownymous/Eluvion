namespace Eluvion.Craft;

/// <summary>A craft whose input an effect takes first.</summary>
public sealed class CraftAfterEffect<TIn, TOut>(IEffect<TIn> origin, ICraft<TIn, TOut> craft) : CraftEnvelope<TIn, TOut>(
    origin.Craft(craft)
)
{
    /// <summary>A function crafting what an effect took first.</summary>
    public CraftAfterEffect(IEffect<TIn> origin, Func<TIn, TOut> valueAsCrafted) : this(origin, new AsCraft<TIn, TOut>(valueAsCrafted))
    { }

    /// <summary>An async function crafting what an effect took first.</summary>
    public CraftAfterEffect(IEffect<TIn> origin, Func<TIn, Task<TOut>> valueAsCrafted) : this(origin, new AsCraft<TIn, TOut>(valueAsCrafted))
    { }
}
