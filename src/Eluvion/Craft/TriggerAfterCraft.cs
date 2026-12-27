using Eluvion.Trigger;

namespace Eluvion.Craft;

/// <summary>A craft with a trigger fired after crafting.</summary>
public sealed class TriggerAfterCraft<TIn, TOut>(ICraft<TIn, TOut> origin, ITrigger trigger) : CraftEnvelope<TIn, TOut>(
    origin.Trigger(trigger)
)
{
    /// <summary>A craft with an action fired after it.</summary>
    public TriggerAfterCraft(ICraft<TIn, TOut> origin, Action act) : this(origin, new AsTrigger(act))
    { }

    /// <summary>A craft with an async action fired after it.</summary>
    public TriggerAfterCraft(ICraft<TIn, TOut> origin, Func<Task> act) : this(origin, new AsTrigger(act))
    { }
}
