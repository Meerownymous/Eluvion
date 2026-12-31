using System.Runtime.CompilerServices;

namespace Eluvion.Craft;

/// <summary>Craft that behaves like the given one.</summary>
public abstract class CraftEnvelope<TIn, TOut>(ICraft<TIn,TOut> inner) : ICraft<TIn, TOut>
{
    /// <summary>Craft that behaves like the given async function.</summary>
    public CraftEnvelope(Func<TIn, Task<TOut>> valueAsCrafted) : this(new AsCraft<TIn, TOut>(valueAsCrafted))
    { }

    /// <summary>Craft that behaves like the given cancellable async function.</summary>
    [OverloadResolutionPriority(1)]
    public CraftEnvelope(Func<TIn, CancellationToken, Task<TOut>> valueAsCrafted) : this(new AsCraft<TIn, TOut>(valueAsCrafted))
    { }

    /// <summary>Craft that behaves like the given synchronous function.</summary>
    public CraftEnvelope(Func<TIn, TOut> valueAsCrafted) : this(new AsCraft<TIn, TOut>(valueAsCrafted))
    { }
    
    public Task<TOut> Yield(TIn value, CancellationToken cancel = default) => inner.Yield(value, cancel);
    
    public ICraft<TIn, TOut> Trigger(ITrigger trigger) =>
        new CraftLink<TIn, TOut, TOut>(this, new Unchanged<TOut>(trigger));

    public ICraft<TIn, TOut> Effect(IEffect<TOut> effect) =>
        new CraftLink<TIn, TOut, TOut>(this, new Unchanged<TOut>(effect));

    public ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft) =>
        new CraftLink<TIn, TOut, TOutNext>(this, craft);
}