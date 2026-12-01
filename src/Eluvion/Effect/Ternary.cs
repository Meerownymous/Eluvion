using Eluvion.Fact;
using Tonga;

namespace Eluvion.Effect;

/// <summary>
/// An effect that acts through one of two reactions: the first where the fact holds, the second
/// where it does not. The fact is asked when the chain yields, and the value travels on unchanged
/// whichever reaction ran.
/// </summary>
public sealed class Ternary<T>(IFact condition, IEffect<T> onTrue, IEffect<T> onFalse)
    : EffectEnvelope<T>(ipt =>
        (condition.IsTrue() ? onTrue : onFalse).Act(ipt)
    )
{
    /// <summary>An effect picking one of two reactions, asking the given condition anew at every yield.</summary>
    public Ternary(Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse) : this(
        new Rechecked(condition), onTrue, onFalse
    )
    { }

    /// <summary>An effect firing one of two triggers, depending on whether the given fact holds.</summary>
    public Ternary(IFact condition, ITrigger onTrue, ITrigger onFalse) : this(
        condition, new AsEffect<T>(onTrue), new AsEffect<T>(onFalse)
    )
    { }

    /// <summary>An effect firing one of two triggers, asking the given condition anew at every yield.</summary>
    public Ternary(Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : this(
        new Rechecked(condition), onTrue, onFalse
    )
    { }
}
