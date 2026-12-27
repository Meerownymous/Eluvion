using Eluvion.Trigger;

namespace Eluvion.Flow;

/// <summary>A flow with a trigger fired after every value.</summary>
public sealed class TriggerFlow<T>(IFlow<T> origin, ITrigger trigger) : FlowEnvelope<T>(
    origin.Trigger(trigger)
)
{
    /// <summary>A flow with an action fired after every value.</summary>
    public TriggerFlow(IFlow<T> origin, Action act) : this(origin, new AsTrigger(act))
    { }

    /// <summary>A flow with an async action fired after every value.</summary>
    public TriggerFlow(IFlow<T> origin, Func<Task> act) : this(origin, new AsTrigger(act))
    { }
}
