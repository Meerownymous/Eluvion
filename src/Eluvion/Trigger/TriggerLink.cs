namespace Eluvion.Trigger;

/// <summary>Two triggers that fire one after the other.</summary>
public sealed class TriggerLink(ITrigger first, ITrigger second) : TriggerEnvelope(() => FireBoth(first, second))
{
    private static async Task FireBoth(ITrigger first, ITrigger second)
    {
        await first.Fire();
        await second.Fire();
    }
}
