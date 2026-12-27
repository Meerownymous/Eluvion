using Eluvion.Trigger;

namespace Eluvion.Effect;

/// <summary>An effect made of a step and the branch after it, whose way the condition picks at every act.</summary>
public sealed class BranchEffect<T> : EffectEnvelope<T>
{
    /// <summary>An effect with one of two effects applied after it.</summary>
    public BranchEffect(IEffect<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse) : base(
        origin.Effect(
            new EffectBranch<T>(condition, onTrue, onFalse)
        )
    )
    { }

    /// <summary>An effect with one of two triggers fired after it.</summary>
    public BranchEffect(IEffect<T> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : base(
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        )
    )
    { }

    /// <summary>One of two effects, behind a trigger.</summary>
    public BranchEffect(ITrigger origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse) : base(
        origin.Effect(
            new EffectBranch<T>(condition, onTrue, onFalse)
        )
    )
    { }
}
