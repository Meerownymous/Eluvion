namespace Eluvion.Craft;

/// <summary>A craft built from the given async transformation function.</summary>
public sealed class AsCraft<TIn,TOut>(Func<TIn,Task<TOut>> valueAsCrafted) : ICraft<TIn,TOut>
{
    /// <summary>A craft built from the given synchronous transformation function.</summary>
    public AsCraft(Func<TIn,TOut> valueAsCrafted) : this(value =>
        Task.FromResult(
            valueAsCrafted(value)
        )
    )
    { }

    public async Task<TOut> Yield(TIn value) => await valueAsCrafted(value);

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

public static partial class CraftSmarts
{
    /// <summary>A craft transforming through this function.</summary>
    public static ICraft<TIn, TOut> AsCraft<TIn, TOut>(this Func<TIn, TOut> valueAsCrafted) =>
        new AsCraft<TIn, TOut>(valueAsCrafted);

    /// <summary>A craft transforming through this async function.</summary>
    public static ICraft<TIn, TOut> AsCraft<TIn, TOut>(this Func<TIn, Task<TOut>> valueAsCrafted) =>
        new AsCraft<TIn, TOut>(valueAsCrafted);
}
