namespace Eluvion.Craft;

/// <summary>Craft that behaves like the given one and that a function converts to implicitly.</summary>
public sealed class CraftMorph<TIn,TOut>(ICraft<TIn,TOut> craft) : CraftEnvelope<TIn,TOut>(craft)
{
    public static implicit operator CraftMorph<TIn,TOut>(Func<TIn,TOut> valueAsCrafted) => 
        new(new AsCraft<TIn,TOut>(valueAsCrafted));
}