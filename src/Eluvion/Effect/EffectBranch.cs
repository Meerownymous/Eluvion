namespace Eluvion.Effect;

/// <summary>
/// An effect that acts through one of two reactions: the first where the condition holds, the
/// second where it does not. The condition is asked when the chain yields, and the value travels
/// on unchanged whichever reaction ran.
/// </summary>
public sealed class EffectBranch<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : EffectEnvelope<T>(ipt =>
        (condition() ? onTrue : onFalse).Act(ipt)
    )
{ }
