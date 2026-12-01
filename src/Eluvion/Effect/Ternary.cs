namespace Eluvion.Effect;

/// <summary>
/// An effect that acts through one of two reactions: the first where the condition holds, the
/// second where it does not. The condition is asked when the chain yields, and the value travels
/// on unchanged whichever reaction ran.
/// </summary>
public sealed class Ternary<T>(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : EffectEnvelope<T>(ipt =>
        (condition() ? onTrue : onFalse).Act(ipt)
    )
{
    /// <summary>An effect firing one of two triggers, the one the condition picks at every yield.</summary>
    public Ternary(Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : this(
        condition, new AsEffect<T>(onTrue), new AsEffect<T>(onFalse)
    )
    { }
}
