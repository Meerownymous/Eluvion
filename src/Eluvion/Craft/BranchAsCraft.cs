namespace Eluvion.Craft;

/// <summary>Craft that uses one of two crafts, chosen by its condition at every yield.</summary>
/// <remarks>Where the two paths make different things, the result is a union, and <c>Cases</c> acts on it.</remarks>
public sealed class BranchAsCraft<TIn, TOut>(
    Func<bool> condition,
    ICraft<TIn, TOut> onTrue,
    ICraft<TIn, TOut> onFalse
) : CraftEnvelope<TIn, TOut>((value, cancel) =>
    (condition() ? onTrue : onFalse).Yield(value, cancel)
)
{ }

public static partial class CraftSmarts
{
    /// <summary>This craft, with its output crafted further by one of two crafts, chosen by the condition at every yield.</summary>
    public static ICraft<TInput, TCraftedFurther> Branch<TInput, TCrafted, TCraftedFurther>(
        this ICraft<TInput, TCrafted> origin,
        Func<bool> condition,
        ICraft<TCrafted, TCraftedFurther> onTrue,
        ICraft<TCrafted, TCraftedFurther> onFalse
    ) =>
        origin.Craft(new BranchAsCraft<TCrafted, TCraftedFurther>(condition, onTrue, onFalse));
}
