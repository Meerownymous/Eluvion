using Eluvion.Trigger;

namespace Eluvion.Tests.Examples;

/// <summary>Trigger that fires even if the token is cancelled, and notes each time in the given list.</summary>
public sealed class TokenIgnoringTrigger(IList<int> values) : TriggerEnvelope(() => { }), ITrigger
{
    Task ITrigger.Fire(CancellationToken cancel)
    {
        values.Add(1);
        return Task.CompletedTask;
    }
}
