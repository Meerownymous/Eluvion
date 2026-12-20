using Eluvion.Watch;

namespace Eluvion.Craft;

/// <summary>A craft delegating to another one.</summary>
public abstract class CraftEnvelope<TIn, TOut>(ICraft<TIn,TOut> inner) : ICraft<TIn, TOut>
{
    /// <summary>A craft delegating to the given async function.</summary>
    public CraftEnvelope(Func<TIn, Task<TOut>> valueAsCrafted) : this(
        new AsCraft<TIn, TOut>(valueAsCrafted)
    )
    { }

    /// <summary>A craft delegating to the given synchronous function.</summary>
    public CraftEnvelope(Func<TIn, TOut> valueAsCrafted) : this(
        new AsCraft<TIn, TOut>(valueAsCrafted)
    )
    { }
    
    public Task<TOut> Yield(TIn value) => Watching.Crafted(this, value, () => inner.Yield(value));
    
    public ICraft<TIn, TOut> Trigger(ITrigger trigger) =>
        new CraftLink<TIn, TOut, TOut>(
            this,
            new Unchanged<TOut>(trigger)
        );

    public ICraft<TIn, TOut> Effect(IEffect<TOut> effect) =>
        new CraftLink<TIn, TOut, TOut>(
            this,
            new Unchanged<TOut>(effect)
        );

    public ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft) =>
        new CraftLink<TIn, TOut, TOutNext>(this, craft);
}