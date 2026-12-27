namespace Eluvion.Craft;

/// <summary>A craft made of one of two, whose input an effect takes first.</summary>
public sealed class BranchAfterEffect<TIn, TOut>(
    IEffect<TIn> origin,
    Func<bool> condition,
    ICraft<TIn, TOut> onTrue,
    ICraft<TIn, TOut> onFalse
) : CraftEnvelope<TIn, TOut>(
    origin.Craft(
        new CraftBranch<TIn, TOut>(condition, onTrue, onFalse)
    )
);
