namespace Eluvion.Trigger;

/// <summary>A trigger fired after another one.</summary>
public sealed class TriggerAfterTrigger(ITrigger origin, ITrigger trigger) : TriggerEnvelope(
    origin.Trigger(trigger)
)
{
    /// <summary>An action fired after a trigger.</summary>
    public TriggerAfterTrigger(ITrigger origin, Action act) : this(origin, new AsTrigger(act))
    { }

    /// <summary>An async action fired after a trigger.</summary>
    public TriggerAfterTrigger(ITrigger origin, Func<Task> act) : this(origin, new AsTrigger(act))
    { }
}
