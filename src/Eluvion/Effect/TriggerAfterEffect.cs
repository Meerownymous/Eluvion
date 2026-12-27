using Eluvion.Trigger;

namespace Eluvion.Effect;

/// <summary>An effect with a trigger fired after acting.</summary>
public sealed class TriggerAfterEffect<T>(IEffect<T> origin, ITrigger trigger) : EffectEnvelope<T>(
    origin.Trigger(trigger)
)
{
    /// <summary>An effect with an action fired after it.</summary>
    public TriggerAfterEffect(IEffect<T> origin, Action act) : this(origin, new AsTrigger(act))
    { }

    /// <summary>An effect with an async action fired after it.</summary>
    public TriggerAfterEffect(IEffect<T> origin, Func<Task> act) : this(origin, new AsTrigger(act))
    { }
}
