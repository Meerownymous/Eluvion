using Eluvion.Trigger;

namespace Eluvion.Tests.Examples;

/// <summary>The given trigger, which fires even if the token is cancelled.</summary>
public sealed class TokenIgnoringTrigger(ITrigger trigger) : TriggerEnvelope(trigger), ITrigger
{
    Task ITrigger.Fire(CancellationToken cancel) => Fire();
}
