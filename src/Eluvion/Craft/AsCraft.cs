using System.Runtime.CompilerServices;

namespace Eluvion.Craft;

/// <summary>Craft made of a cancellable async function.</summary>
[method: OverloadResolutionPriority(1)]
public sealed class AsCraft<TIn,TOut>(Func<TIn,CancellationToken,Task<TOut>> valueAsCrafted) : ICraft<TIn,TOut>
{
    /// <summary>Craft made of an async function.</summary>
    public AsCraft(Func<TIn,Task<TOut>> valueAsCrafted) : this((value, _) => valueAsCrafted(value))
    { }

    /// <summary>Craft made of a synchronous function.</summary>
    public AsCraft(Func<TIn,TOut> valueAsCrafted) : this(value =>
        Task.FromResult(valueAsCrafted(value))
    )
    { }

    public async Task<TOut> Yield(TIn value, CancellationToken cancel = default)
    {
        cancel.ThrowIfCancellationRequested();
        return await valueAsCrafted(value, cancel);
    }

    public ICraft<TIn, TOut> Trigger(ITrigger trigger) =>
        new CraftLink<TIn, TOut, TOut>(this, new Unchanged<TOut>(trigger));

    public ICraft<TIn, TOut> Effect(IEffect<TOut> effect) =>
        new CraftLink<TIn, TOut, TOut>(this, new Unchanged<TOut>(effect));


    public ICraft<TIn, TOutNext> Craft<TOutNext>(ICraft<TOut, TOutNext> craft) =>
        new CraftLink<TIn, TOut, TOutNext>(this, craft);
}

public static partial class CraftSmarts
{
    /// <summary>Craft made of this function.</summary>
    public static ICraft<TIn, TOut> AsCraft<TIn, TOut>(this Func<TIn, TOut> valueAsCrafted) =>
        new AsCraft<TIn, TOut>(valueAsCrafted);

    /// <summary>Craft made of this async function.</summary>
    public static ICraft<TIn, TOut> AsCraft<TIn, TOut>(this Func<TIn, Task<TOut>> valueAsCrafted) =>
        new AsCraft<TIn, TOut>(valueAsCrafted);

    /// <summary>Craft made of this cancellable async function.</summary>
    public static ICraft<TIn, TOut> AsCraft<TIn, TOut>(this Func<TIn, CancellationToken, Task<TOut>> valueAsCrafted) =>
        new AsCraft<TIn, TOut>(valueAsCrafted);

    /// <summary>This craft, with its output crafted further by a function.</summary>
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, TCraftedFurther> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted));

    /// <summary>This craft, with its output crafted further by an async function.</summary>
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, Task<TCraftedFurther>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted));

    /// <summary>This craft, with its output crafted further by a cancellable async function.</summary>
    [OverloadResolutionPriority(1)]
    public static ICraft<TInput, TCraftedFurther> Craft<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin, Func<TCrafted, CancellationToken, Task<TCraftedFurther>> valueAsCrafted
    ) =>
        origin.Craft(new AsCraft<TCrafted, TCraftedFurther>(valueAsCrafted));
}
