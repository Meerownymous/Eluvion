using Eluvion.Trigger;

namespace Eluvion.Seed;

/// <summary>A seed with a trigger fired after yielding.</summary>
public sealed class TriggerSeed<T>(ISeed<T> origin, ITrigger trigger) : SeedEnvelope<T>(
    origin.Trigger(trigger)
)
{
    /// <summary>A seed with an action fired after it.</summary>
    public TriggerSeed(ISeed<T> origin, Action act) : this(origin, new AsTrigger(act))
    { }

    /// <summary>A seed with an async action fired after it.</summary>
    public TriggerSeed(ISeed<T> origin, Func<Task> act) : this(origin, new AsTrigger(act))
    { }
}
