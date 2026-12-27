using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Trigger;

namespace Eluvion.Flow;

/// <summary>A flow with one of two reactions to every value, the one the condition picks for each value.</summary>
public sealed class BranchFlow<T> : FlowEnvelope<T>
{
    /// <summary>A flow with one of two effects applied to every value.</summary>
    public BranchFlow(IFlow<T> origin, Func<bool> condition, IEffect<T> onTrue, IEffect<T> onFalse) : base(
        origin.Effect(
            new EffectBranch<T>(condition, onTrue, onFalse)
        )
    )
    { }

    /// <summary>A flow with one of two triggers fired after every value.</summary>
    public BranchFlow(IFlow<T> origin, Func<bool> condition, ITrigger onTrue, ITrigger onFalse) : base(
        origin.Trigger(
            new TriggerBranch(condition, onTrue, onFalse)
        )
    )
    { }
}

/// <summary>A flow with every value crafted by one of two crafts, the one the condition picks for each value.</summary>
public sealed class BranchFlow<T, TSpawned> : FlowEnvelope<TSpawned>
{
    /// <summary>A flow with every value crafted by one of two crafts.</summary>
    public BranchFlow(IFlow<T> origin, Func<bool> condition, ICraft<T, TSpawned> onTrue, ICraft<T, TSpawned> onFalse) : base(
        origin.Craft(
            new CraftBranch<T, TSpawned>(condition, onTrue, onFalse)
        )
    )
    { }
}
