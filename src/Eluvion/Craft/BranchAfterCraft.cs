using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Craft;

/// <summary>A craft made of a step and the branch after it, whose way the condition picks at every yield.</summary>
public sealed class BranchAfterCraft<TIn, TOut> : CraftEnvelope<TIn, TOut>
{
    /// <summary>A craft with one of two effects applied to its output.</summary>
    public BranchAfterCraft(ICraft<TIn, TOut> origin, Func<bool> condition, IEffect<TOut> onTrue, IEffect<TOut> onFalse) : base(
        origin.Effect(
            new EffectBranch<TOut>(condition, onTrue, onFalse)
        )
    )
    { }

    /// <summary>A craft with one of two triggers fired after crafting.</summary>
    public BranchAfterCraft(ICraft<TIn, TOut> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : base(
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        )
    )
    { }
}

/// <summary>A craft with its output crafted further by one of two crafts, the one the condition picks at every yield.</summary>
public sealed class BranchAfterCraft<TIn, TMid, TOut> : CraftEnvelope<TIn, TOut>
{
    /// <summary>A craft with its output crafted further by one of two crafts.</summary>
    public BranchAfterCraft(ICraft<TIn, TMid> origin, Func<bool> condition, ICraft<TMid, TOut> onTrue, ICraft<TMid, TOut> onFalse) : base(
        origin.Craft(
            new CraftBranch<TMid, TOut>(condition, onTrue, onFalse)
        )
    )
    { }
}
