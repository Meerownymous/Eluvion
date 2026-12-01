namespace Eluvion.Craft;

/// <summary>
/// A craft that yields through one of two crafts: the first where the condition holds, the second
/// where it does not. Both deliver the same type, so the chain carries one value onwards; where the
/// two paths deliver types of their own, the result is a union and <c>Cases</c> acts on it. The
/// condition is asked at every yield.
/// </summary>
public sealed class CraftBranch<TIn, TOut>(
    Func<bool> condition,
    ICraft<TIn, TOut> onTrue,
    ICraft<TIn, TOut> onFalse
) : CraftEnvelope<TIn, TOut>(ipt =>
    (condition() ? onTrue : onFalse).Yield(ipt)
)
{ }
