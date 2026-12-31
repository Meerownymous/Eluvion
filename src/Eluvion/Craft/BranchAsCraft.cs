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
