namespace Eluvion.Craft;

/// <summary>A craft that yields through one of two crafts, the one its condition picks at every yield.</summary>
/// <remarks>Where the two paths make different things, the result is a union, and <c>Cases</c> acts on it.</remarks>
public sealed class BranchAsCraft<TIn, TOut>(
    Func<bool> condition,
    ICraft<TIn, TOut> onTrue,
    ICraft<TIn, TOut> onFalse
) : CraftEnvelope<TIn, TOut>(value =>
    (condition() ? onTrue : onFalse).Yield(value)
)
{ }
