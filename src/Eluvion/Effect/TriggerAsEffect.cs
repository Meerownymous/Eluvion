namespace Eluvion.Effect;

/// <summary>Effect that fires the given trigger and ignores its input.</summary>
public sealed class TriggerAsEffect<T>(ITrigger trigger) : EffectEnvelope<T>((_, cancel) => trigger.Fire(cancel))
{ }
