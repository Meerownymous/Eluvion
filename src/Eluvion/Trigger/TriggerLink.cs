namespace Eluvion.Trigger;

/// <summary>Two triggers that fire one after the other.</summary>
public sealed class TriggerLink(ITrigger first, ITrigger second) : TriggerEnvelope(cancel => FireBoth(first, second, cancel))
{
    private static async Task FireBoth(ITrigger first, ITrigger second, CancellationToken cancel)
    {
        await first.Fire(cancel);
        cancel.ThrowIfCancellationRequested();
        await second.Fire(cancel);
    }
}
