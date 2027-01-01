namespace Eluvion.Trigger;

/// <summary>Two triggers that fire one after the other.</summary>
public sealed class TriggerLink(ITrigger first, ITrigger second) : TriggerEnvelope(async cancel =>
{
    await first.Fire(cancel);
    cancel.ThrowIfCancellationRequested();
    await second.Fire(cancel);
})
{ }
