namespace Eluvion.Effect;

/// <summary>An effect that fires the given trigger, ignoring its input.</summary>
public sealed class TriggerAsEffect<T>(ITrigger trigger) : EffectEnvelope<T>(_ => trigger.Fire())
{ }
