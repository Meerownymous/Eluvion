namespace Eluvion.Craft;

/// <summary>A craft made of one of two, with a trigger fired ahead of it.</summary>
public sealed class BranchAfterTrigger<TIn, TOut>(
    ITrigger origin,
    Func<bool> condition,
    ICraft<TIn, TOut> onTrue,
    ICraft<TIn, TOut> onFalse
) : CraftEnvelope<TIn, TOut>(
    origin.Craft(
        new CraftBranch<TIn, TOut>(condition, onTrue, onFalse)
    )
);
