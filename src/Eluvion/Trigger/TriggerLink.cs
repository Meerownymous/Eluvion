namespace Eluvion.Trigger;

/// <summary>Two triggers that fire in sequence.</summary>
public sealed class TriggerLink(ITrigger first, ITrigger second) : TriggerEnvelope(() => Fired(first, second))
{
    private static async Task Fired(ITrigger first, ITrigger second)
    {
        await first.Fire();
        await second.Fire();
    }
}
